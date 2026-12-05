namespace Edison.ServidorDeComprobantes.Notificaciones;

public interface IFormatoWebhook
{
    string Nombre { get; }

    object CrearCuerpo(ComprobanteGenerado comprobante);
}
