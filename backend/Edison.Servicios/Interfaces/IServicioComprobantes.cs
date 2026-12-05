using Edison.Dominio;

namespace Edison.Servicios.Interfaces;

public interface IServicioComprobantes
{
    Task GuardarAsync(Reserva reserva, CancellationToken ct = default);
    string Obtener(string idReserva);
}
