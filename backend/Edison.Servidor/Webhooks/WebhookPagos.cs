using System.Security.Cryptography;
using System.Text;
using Edison.Comun;
using Edison.Dominio;
using Edison.Servicios;
using Edison.Servidor.Config;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.Servidor.Webhooks;

public static class WebhookPagos
{
    public const string CabeceraToken = "X-Edison-Token";

    public static void MapearWebhookPagos(this WebApplication app)
    {
        byte[] secreto = Encoding.UTF8.GetBytes(
            Configuracion.Leer(ClavesConfig.SecretoWebhookPagos, "edison-webhook-dev"));

        app.MapPost("/webhooks/pagos", async (NotificacionPagoDto notificacion, HttpRequest solicitud, ServicioVentas servicioVentas, CancellationToken ct) =>
        {
            byte[] recibido = Encoding.UTF8.GetBytes(solicitud.Headers[CabeceraToken].ToString());

            if (!CryptographicOperations.FixedTimeEquals(recibido, secreto))
            {
                return Results.Problem(statusCode: StatusCodes.Status401Unauthorized,
                    title: "Token de webhook inválido.");
            }

            if (string.IsNullOrWhiteSpace(notificacion.IdPago) || string.IsNullOrWhiteSpace(notificacion.IdReserva))
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest,
                    title: "La notificación debe incluir idPago e idReserva.");
            }

            try
            {
                Venta venta = await servicioVentas.RegistrarVentaAsync(notificacion.IdReserva, notificacion.IdPago, ct);
                Consola.Info($"Venta {venta.Id} registrada para la reserva {venta.Reserva.Id} (pago {venta.IdPago}).");

                return Results.Ok(new VentaRegistradaDto(
                    venta.Id, venta.Reserva.Id, venta.IdPago, venta.Importe, venta.FechaYHora));
            }
            catch (KeyNotFoundException ex)
            {
                return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: ex.Message);
            }
        });
    }
}
