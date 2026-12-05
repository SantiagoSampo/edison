using System.Security.Cryptography;
using System.Text;
using Edison.Comun;
using Edison.Contratos.Grpc;
using Edison.Servicios;
using Edison.ServidorDePagos.Config;
using Grpc.Core;

namespace Edison.ServidorDePagos.ServiciosGrpc;

public class ServicioPagosInternosGrpc(ServicioPagos servicioPagos) : PagosInternos.PagosInternosBase
{
    public const string ClaveToken = "x-edison-token";

    private static readonly byte[] Secreto = Encoding.UTF8.GetBytes(
        Configuracion.Leer(ClavesConfig.SecretoWebhookPagos, "edison-webhook-dev"));

    public override async Task<RespuestaPagoVigente> TienePagoVigente(
        SolicitudPagoVigente solicitud,
        ServerCallContext contexto)
    {
        byte[] recibido = Encoding.UTF8.GetBytes(contexto.RequestHeaders.GetValue(ClaveToken) ?? string.Empty);

        if (!CryptographicOperations.FixedTimeEquals(recibido, Secreto))
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Token interno inválido."));
        }

        bool tienePagoVigente = await servicioPagos.TienePagoVigenteAsync(solicitud.IdReserva, contexto.CancellationToken);
        return new RespuestaPagoVigente { TienePagoVigente = tienePagoVigente };
    }
}
