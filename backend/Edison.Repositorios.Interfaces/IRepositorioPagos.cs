using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioPagos
{
    Task<Pago?> ObtenerAsync(string id, CancellationToken ct);
    Task<bool> ExistePagoVigenteAsync(string idReserva, CancellationToken ct);
    Task<List<Pago>> ObtenerPorUsuarioAsync(string usuario, CancellationToken ct);
    Task<List<Pago>> ObtenerPorReservaAsync(string idReserva, string usuario, CancellationToken ct);
    Task<List<Pago>> ObtenerAcreditadosSinNotificarAsync(CancellationToken ct);
    Task<List<Pago>> ObtenerPendientesAsync(CancellationToken ct);
    Task<List<string>> ObtenerReservasConPagoVigenteAsync(string usuario, CancellationToken ct);
    Task AgregarAsync(Pago pago, CancellationToken ct);
    Task ActualizarAsync(Pago pago, CancellationToken ct);
}
