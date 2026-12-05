namespace Edison.ServidorDeComprobantes.Notificaciones;

public interface INotificadorComprobantes
{
    Task NotificarAsync(ComprobanteGenerado comprobante, CancellationToken ct);
}
