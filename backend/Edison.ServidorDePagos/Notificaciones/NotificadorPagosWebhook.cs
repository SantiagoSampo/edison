using System.Net;
using Edison.Comun;
using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Servicios.Interfaces;
using Edison.ServidorDePagos.Config;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.ServidorDePagos.Notificaciones;

public class NotificadorPagosWebhook(HttpClient http, ILogger<NotificadorPagosWebhook> logger) : INotificadorPagos
{
    private static readonly string UrlWebhook =
        Configuracion.Leer(ClavesConfig.UrlWebhookPrincipal, "http://localhost:8084/webhooks/pagos");

    public bool Activado =>
        bool.TryParse(Configuracion.Leer(ClavesConfig.NotificarPagos, "true"), out bool activado) && activado;

    public async Task NotificarAsync(Pago pago, CancellationToken ct)
    {
        if (!Activado || pago.Estado != PagoEstado.Acreditado || pago.NotificadoAlPrincipal)
        {
            return;
        }

        NotificacionPagoDto notificacion = new(pago.Id, pago.IdReserva, pago.FechaProcesado ?? DateTime.UtcNow);

        try
        {
            using HttpResponseMessage respuesta = await http.PostAsJsonAsync(UrlWebhook, notificacion, ct);

            if (respuesta.IsSuccessStatusCode)
            {
                pago.NotificadoAlPrincipal = true;
                pago.ErrorNotificacion = null;
                logger.LogInformation("Pago {IdPago} notificado al principal.", pago.Id);
                return;
            }

            if (respuesta.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound or HttpStatusCode.Conflict)
            {
                string detalle = await respuesta.Content.ReadAsStringAsync(ct);
                string error = $"HTTP {(int)respuesta.StatusCode}: {detalle}";
                pago.ErrorNotificacion = error.Length > 500 ? error[..500] : error;
                logger.LogError("El principal rechazó el pago {IdPago}: {Error}", pago.Id, pago.ErrorNotificacion);
                return;
            }

            logger.LogWarning("El principal respondió {Estado} para el pago {IdPago}; se reintentará.",
                (int)respuesta.StatusCode, pago.Id);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning("Principal no disponible para el pago {IdPago}: {Mensaje}. Se reintentará.", pago.Id, ex.Message);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("Tiempo de espera agotado notificando el pago {IdPago}. Se reintentará.", pago.Id);
        }
    }
}
