using System.Net.Sockets;
using Edison.Comun;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Microsoft.Extensions.DependencyInjection;

namespace Edison.Servidor;

public class ManejadorCliente(Socket socket, ServidorEdison servidorEdison)
{
    private readonly Socket _socket = socket;
    private readonly ServidorEdison _servidorEdison = servidorEdison;
    private readonly ProtocoloHelper _protocoloHelper = new(socket);
    private volatile bool _conectado;

    public async Task IniciarAsync(CancellationToken ct)
    {
        if (_conectado)
        {
            throw new InvalidOperationException("Cliente ya conectado");
        }

        _conectado = true;
        await BucleDeMensajesAsync(ct);
    }

    private async Task BucleDeMensajesAsync(CancellationToken ct)
    {
        try
        {
            while (_conectado && !ct.IsCancellationRequested)
            {
                Solicitud solicitud = await Solicitud.RecibirAsync(_protocoloHelper, ct);
                using IServiceScope scope = _servidorEdison.CrearScope();
                Enrutador enrutador = scope.ServiceProvider.GetRequiredService<Enrutador>();
                Respuesta respuesta = await enrutador.ProcesarAsync(solicitud, ct);

                if (!solicitud.CuerpoConsumido)
                {
                    await solicitud.DescartarCuerpoAsync(ct);
                }

                await respuesta.EnviarAsync(_protocoloHelper, ct);
            }
        }
        catch (OperationCanceledException)
            when (ct.IsCancellationRequested)
        {
        }
        catch (SocketException)
        {
        }
        catch (IOException)
        {
        }
        catch (InvalidDataException)
        {
        }
        catch (ArgumentException)
        {
        }
        catch (OverflowException)
        {
        }
        finally
        {
            Finalizar();
            _servidorEdison.EliminarCliente(this);
        }
    }

    public void Finalizar()
    {
        _conectado = false;
        _socket.Close();
    }
}
