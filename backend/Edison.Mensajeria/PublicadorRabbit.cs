using Edison.Comun;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;

namespace Edison.Mensajeria;

public sealed class PublicadorRabbit(ColaEventos cola, OpcionesRabbit opciones) : BackgroundService
{
    private static readonly TimeSpan EsperaEntreReintentos = TimeSpan.FromSeconds(5);

    private IConnection? _conexion;
    private IChannel? _canal;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (EventoPendiente evento in cola.LeerTodos(stoppingToken))
        {
            await PublicarConReintentosAsync(evento, stoppingToken);
        }
    }

    private async Task PublicarConReintentosAsync(EventoPendiente evento, CancellationToken ct)
    {
        while (true)
        {
            try
            {
                IChannel canal = await ObtenerCanalAsync(ct);

                BasicProperties propiedades = new()
                {
                    Persistent = true,
                    ContentType = "application/json",
                    MessageId = evento.IdEvento.ToString("N"),
                    Type = evento.RoutingKey
                };

                await canal.BasicPublishAsync(NombresMensajeria.Exchange, evento.RoutingKey, mandatory: false,
                    basicProperties: propiedades, body: evento.Cuerpo, cancellationToken: ct);

                Consola.Info($"Evento publicado: {evento.RoutingKey} ({evento.IdEvento:N}).");
                return;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception e)
            {
                Consola.Error($"No se pudo publicar {evento.RoutingKey}: {e.Message}. " +
                              $"Reintentando en {EsperaEntreReintentos.TotalSeconds} s.");
                await CerrarAsync();
                await Task.Delay(EsperaEntreReintentos, ct);
            }
        }
    }

    private async Task<IChannel> ObtenerCanalAsync(CancellationToken ct)
    {
        if (_canal is { IsOpen: true })
        {
            return _canal;
        }

        await CerrarAsync();

        _conexion = await ConexionRabbit.CrearAsync(opciones, "Edison.Servidor", ct);
        _canal = await _conexion.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
            ct);

        await Topologia.DeclararAsync(_canal, ct);
        Consola.Info($"Conectado a RabbitMQ en {opciones.Host}:{opciones.Puerto}.");
        return _canal;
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
