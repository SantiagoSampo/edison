using System.Net.Http.Json;
using Edison.Comun;

namespace Edison.ServidorDeComprobantes.Notificaciones;

public sealed class NotificadorWebhook(HttpClient http, IFormatoWebhook formato, Uri url) : INotificadorComprobantes
{
    public async Task NotificarAsync(ComprobanteGenerado comprobante, CancellationToken ct)
    {
        try
        {
            using HttpResponseMessage respuesta =
                await http.PostAsJsonAsync(url, formato.CrearCuerpo(comprobante), ct);

            if (respuesta.IsSuccessStatusCode)
            {
                Consola.Info($"Webhook ({formato.Nombre}) notificado: comprobante de la venta {comprobante.IdVenta}.");
                return;
            }

            Consola.Error($"El webhook respondió {(int)respuesta.StatusCode} para la venta {comprobante.IdVenta}.");
        }
        catch (HttpRequestException e)
        {
            Consola.Error($"No se pudo notificar al webhook la venta {comprobante.IdVenta}: {e.Message}");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            Consola.Error($"El webhook no respondió a tiempo para la venta {comprobante.IdVenta}.");
        }
    }
}
