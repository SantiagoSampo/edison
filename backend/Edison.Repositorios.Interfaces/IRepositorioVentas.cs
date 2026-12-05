using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioVentas
{
    Task<Venta?> ObtenerPorPagoAsync(string idPago, CancellationToken ct = default);
    Task AgregarAsync(Venta venta, CancellationToken ct = default);
}
