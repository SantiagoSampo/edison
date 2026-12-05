namespace Edison.ServidorDeComprobantes.Notificaciones;

public sealed class FormatoWebhookGenerico : IFormatoWebhook
{
    public string Nombre => "generico";

    public object CrearCuerpo(ComprobanteGenerado comprobante) => new
    {
        evento = "comprobante.generado",
        idVenta = comprobante.IdVenta,
        modelo = comprobante.Modelo,
        comprador = comprobante.Comprador,
        cantidad = comprobante.Cantidad,
        importe = comprobante.Importe,
        fechaVentaUtc = comprobante.FechaVentaUtc,
        archivo = comprobante.Archivo
    };
}
