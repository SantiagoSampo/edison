namespace Edison.ServidorDeComprobantes.Notificaciones;

public sealed class NotificadorDesactivado : INotificadorComprobantes
{
    public Task NotificarAsync(ComprobanteGenerado comprobante, CancellationToken ct) => Task.CompletedTask;
}
