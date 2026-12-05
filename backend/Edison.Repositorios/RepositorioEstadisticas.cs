using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioEstadisticas(ContextoEstadisticas bd) : IRepositorioEstadisticas
{
    public Task<ModeloEstadistico?> ObtenerModeloAsync(string nombre, CancellationToken ct)
    {
        return bd.Modelos.FirstOrDefaultAsync(m => m.Nombre == nombre, ct);
    }

    public Task<List<ModeloEstadistico>> ObtenerModelosAsync(CancellationToken ct)
    {
        return bd.Modelos.OrderBy(m => m.Nombre).ToListAsync(ct);
    }

    public Task<ReservaEstadistica?> ObtenerReservaAsync(string idReserva, CancellationToken ct)
    {
        return bd.Reservas.FirstOrDefaultAsync(r => r.IdReserva == idReserva, ct);
    }

    public Task<bool> ExisteVentaAsync(string idVenta, CancellationToken ct)
    {
        return bd.Ventas.AnyAsync(v => v.IdVenta == idVenta, ct);
    }

    public Task<int> ContarReservasConfirmadasAsync(string modelo, CancellationToken ct)
    {
        return bd.Reservas.CountAsync(r => r.Modelo == modelo && !r.Cancelada, ct);
    }

    public Task<List<VentaEstadistica>> ObtenerVentasAsync(string? modelo, DateTime? desde, DateTime? hasta,
        CancellationToken ct)
    {
        IQueryable<VentaEstadistica> ventas = bd.Ventas.AsNoTracking();

        if (modelo != null)
        {
            ventas = ventas.Where(v => v.Modelo == modelo);
        }

        if (desde != null)
        {
            ventas = ventas.Where(v => v.FechaVenta >= desde);
        }

        if (hasta != null)
        {
            ventas = ventas.Where(v => v.FechaVenta < hasta);
        }

        return ventas.ToListAsync(ct);
    }

    public async Task AgregarModeloAsync(ModeloEstadistico modelo, CancellationToken ct)
    {
        bd.Modelos.Add(modelo);
        await bd.SaveChangesAsync(ct);
    }

    public async Task ActualizarModeloAsync(ModeloEstadistico modelo, CancellationToken ct)
    {
        bd.Modelos.Update(modelo);
        await bd.SaveChangesAsync(ct);
    }

    public async Task AgregarReservaAsync(ReservaEstadistica reserva, CancellationToken ct)
    {
        bd.Reservas.Add(reserva);
        await bd.SaveChangesAsync(ct);
    }

    public async Task ActualizarReservaAsync(ReservaEstadistica reserva, CancellationToken ct)
    {
        bd.Reservas.Update(reserva);
        await bd.SaveChangesAsync(ct);
    }

    public async Task AgregarVentaAsync(VentaEstadistica venta, CancellationToken ct)
    {
        bd.Ventas.Add(venta);
        await bd.SaveChangesAsync(ct);
    }
}
