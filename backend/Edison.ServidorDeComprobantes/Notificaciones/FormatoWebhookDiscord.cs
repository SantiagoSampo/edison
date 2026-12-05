using System.Globalization;

namespace Edison.ServidorDeComprobantes.Notificaciones;

public sealed class FormatoWebhookDiscord : IFormatoWebhook
{
    private const int ColorVerde = 0x2ECC71;
    private static readonly CultureInfo Moneda = CultureInfo.GetCultureInfo("en-US");

    public string Nombre => "discord";

    public object CrearCuerpo(ComprobanteGenerado comprobante) => new
    {
        username = "Edison",
        embeds = new[]
        {
            new
            {
                title = "Comprobante generado",
                description = $"Se generó el comprobante de la venta `{comprobante.IdVenta}`.",
                color = ColorVerde,
                fields = new[]
                {
                    new { name = "Modelo", value = comprobante.Modelo, inline = true },
                    new { name = "Cantidad", value = comprobante.Cantidad.ToString(CultureInfo.InvariantCulture), inline = true },
                    new { name = "Importe", value = comprobante.Importe.ToString("C", Moneda), inline = true },
                    new { name = "Comprador", value = comprobante.Comprador, inline = true },
                    new { name = "Archivo", value = comprobante.Archivo, inline = false }
                },
                footer = new { text = "Edison · Servidor de comprobantes" },
                timestamp = DateTime.SpecifyKind(comprobante.FechaVentaUtc, DateTimeKind.Utc)
                    .ToString("o", CultureInfo.InvariantCulture)
            }
        }
    };
}
