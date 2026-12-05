using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioReservas
{
    int SegundosParaProcesarReserva { get; }
    Task<Reserva?> ObtenerAsync(string id, CancellationToken ct = default);
    Task<List<Reserva>> ObtenerPorModeloAsync(Modelo modelo, CancellationToken ct = default);
    Task<List<Reserva>> ObtenerPorUsuarioAsync(Usuario usuario, CancellationToken ct = default);
    Task<List<Reserva>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<uint> ObtenerUnidadesConfirmadasAsync(Modelo modelo, CancellationToken ct = default);
    Task AgregarAsync(Reserva reserva, CancellationToken ct = default);
    Task ActualizarAsync(Reserva reserva, CancellationToken ct = default);
}
