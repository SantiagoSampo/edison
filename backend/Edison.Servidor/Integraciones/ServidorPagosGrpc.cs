using Edison.Comun;
using Edison.Contratos.Grpc;
using Edison.Servicios.Interfaces;
using Edison.Servidor.Config;
using Grpc.Core;

namespace Edison.Servidor.Integraciones;

public class ServidorPagosGrpc(PagosInternos.PagosInternosClient cliente) : IServidorPagos
{
    private const string MensajeNoDisponible = "No se pudo verificar el pago de la reserva. Intente más tarde.";

    private static readonly Metadata Cabeceras = new()
    {
        { "x-edison-token", Configuracion.Leer(ClavesConfig.SecretoWebhookPagos, "edison-webhook-dev") }
    };

    public async Task<bool> TienePagoVigenteAsync(string idReserva, CancellationToken ct)
    {
        try
        {
            RespuestaPagoVigente respuesta = await cliente.TienePagoVigenteAsync(
                new SolicitudPagoVigente { IdReserva = idReserva },
                headers: Cabeceras,
                deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: ct);

            return respuesta.TienePagoVigente;
        }
        catch (RpcException ex) when (!ct.IsCancellationRequested)
        {
            throw new InvalidOperationException(MensajeNoDisponible, ex);
        }
    }
}
