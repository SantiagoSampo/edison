using Edison.Dominio;

namespace Edison.Servicios.Interfaces;

public interface INotificadorPagos
{
    bool Activado { get; }
    Task NotificarAsync(Pago pago, CancellationToken ct);
}
