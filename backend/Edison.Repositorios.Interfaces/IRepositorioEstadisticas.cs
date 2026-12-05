using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioEstadisticas
{
    Task<ModeloEstadistico?> ObtenerModeloAsync(string nombre, CancellationToken ct);
    Task<List<ModeloEstadistico>> ObtenerModelosAsync(CancellationToken ct);
    Task<ReservaEstadistica?> ObtenerReservaAsync(string idReserva, CancellationToken ct);
    Task<bool> ExisteVentaAsync(string idVenta, CancellationToken ct);
    Task<int> ContarReservasConfirmadasAsync(string modelo, CancellationToken ct);
    Task<List<VentaEstadistica>> ObtenerVentasAsync(string? modelo, DateTime? desde, DateTime? hasta, CancellationToken ct);
    Task AgregarModeloAsync(ModeloEstadistico modelo, CancellationToken ct);
    Task ActualizarModeloAsync(ModeloEstadistico modelo, CancellationToken ct);
    Task AgregarReservaAsync(ReservaEstadistica reserva, CancellationToken ct);
    Task ActualizarReservaAsync(ReservaEstadistica reserva, CancellationToken ct);
    Task AgregarVentaAsync(VentaEstadistica venta, CancellationToken ct);
}
