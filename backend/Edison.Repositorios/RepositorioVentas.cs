using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioVentas(DbContext bd) : IRepositorioVentas
{
    private readonly DbSet<Venta> _ventas = bd.Set<Venta>();

    public Task<Venta?> ObtenerPorPagoAsync(string idPago, CancellationToken ct = default)
    {
        return _ventas.FirstOrDefaultAsync(venta => venta.IdPago == idPago, ct);
    }

    public async Task AgregarAsync(Venta venta, CancellationToken ct = default)
    {
        await _ventas.AddAsync(venta, ct);
        await bd.SaveChangesAsync(ct);
    }
}
