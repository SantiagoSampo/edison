using System.Text.Json;
using Edison.Comun;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Edison.Mensajeria;

public abstract class ConsumidorEventosBase(OpcionesRabbit opciones) : BackgroundService
{
    private static readonly TimeSpan EsperaEntreReintentos = TimeSpan.FromSeconds(5);

    private IConnection? _conexion;
    private IChannel? _canal;

    protected abstract string NombreCola { get; }

    protected virtual ushort CantidadPrefetch => 1;

    protected abstract Task ProcesarAsync(string claveDeRuteo, ReadOnlyMemory<byte> cuerpo, CancellationToken ct);

    protected static TEvento Deserializar<TEvento>(ReadOnlyMemory<byte> cuerpo) =>
        JsonSerializer.Deserialize<TEvento>(cuerpo.Span)
        ?? throw new JsonException($"El mensaje no contiene un {typeof(TEvento).Name} válido.");

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await ConectarConReintentosAsync(stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ConectarConReintentosAsync(CancellationToken ct)
    {
        while (true)
        {
            try
            {
                await ConectarAsync(ct);
                return;
            }
            catch (Exception e) when (!ct.IsCancellationRequested)
            {
                Consola.Error($"[{NombreCola}] No se pudo conectar a RabbitMQ: {e.Message}. " +
                              $"Reintentando en {EsperaEntreReintentos.TotalSeconds} s.");
                await CerrarAsync();
                await Task.Delay(EsperaEntreReintentos, ct);
            }
        }
    }

    private async Task ConectarAsync(CancellationToken ct)
    {
        _conexion = await ConexionRabbit.CrearAsync(opciones, GetType().Name, ct);
        IChannel canal = await _conexion.CreateChannelAsync(cancellationToken: ct);
        _canal = canal;

        await Topologia.DeclararAsync(canal, ct);
        await canal.BasicQosAsync(prefetchSize: 0, prefetchCount: CantidadPrefetch, global: false,
            cancellationToken: ct);

        AsyncEventingBasicConsumer consumidor = new(canal);
        consumidor.ReceivedAsync += (_, entrega) => ManejarEntregaAsync(canal, entrega, ct);

        await canal.BasicConsumeAsync(NombreCola, autoAck: false, consumer: consumidor, cancellationToken: ct);
        Consola.Info($"Consumiendo la cola {NombreCola} (prefetch {CantidadPrefetch}).");
    }

    private async Task ManejarEntregaAsync(IChannel canal, BasicDeliverEventArgs entrega, CancellationToken ct)
    {
        try
        {
            await ProcesarAsync(entrega.RoutingKey, entrega.Body, ct);
            await canal.BasicAckAsync(entrega.DeliveryTag, multiple: false, CancellationToken.None);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            await canal.BasicNackAsync(entrega.DeliveryTag, multiple: false, requeue: true, CancellationToken.None);
        }
        catch (Exception e)
        {
            Consola.Error($"[{NombreCola}] No se pudo procesar '{entrega.RoutingKey}' " +
                          $"({entrega.BasicProperties.MessageId}): {e.Message}. " +
                          $"Se envía a {NombresMensajeria.ColaMuertos}.");
            await canal.BasicNackAsync(entrega.DeliveryTag, multiple: false, requeue: false, CancellationToken.None);
        }
    }

    private async Task CerrarAsync()
    {
        await ConexionRabbit.CerrarAsync(_canal, _conexion);
        _canal = null;
        _conexion = null;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        await CerrarAsync();
    }
}
