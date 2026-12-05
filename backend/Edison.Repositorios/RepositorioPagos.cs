using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioPagos(ContextoPagos bd) : IRepositorioPagos
{
    private readonly DbSet<Pago> _pagos = bd.Pagos;

    public Task<Pago?> ObtenerAsync(string id, CancellationToken ct)
    {
        return _pagos.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<bool> ExistePagoVigenteAsync(string idReserva, CancellationToken ct)
    {
        return _pagos.AnyAsync(p => p.IdReserva == idReserva && p.Estado != PagoEstado.Rechazado, ct);
    }

    public Task<List<Pago>> ObtenerPorUsuarioAsync(string usuario, CancellationToken ct)
    {
        return _pagos
            .Where(p => p.Usuario == usuario)
            .OrderByDescending(p => p.FechaCreacion)
            .ToListAsync(ct);
    }

    public Task<List<Pago>> ObtenerPorReservaAsync(string idReserva, string usuario, CancellationToken ct)
    {
        return _pagos
            .Where(p => p.IdReserva == idReserva && p.Usuario == usuario)
            .OrderByDescending(p => p.FechaCreacion)
            .ToListAsync(ct);
    }

    public Task<List<Pago>> ObtenerAcreditadosSinNotificarAsync(CancellationToken ct)
    {
        return _pagos
            .Where(p => p.Estado == PagoEstado.Acreditado
                        && !p.NotificadoAlPrincipal
                        && p.ErrorNotificacion == null)
            .OrderBy(p => p.FechaProcesado)
            .ToListAsync(ct);
    }

    public Task<List<Pago>> ObtenerPendientesAsync(CancellationToken ct)
    {
        return _pagos
            .Where(p => p.Estado == PagoEstado.Pendiente)
            .OrderBy(p => p.FechaCreacion)
            .ToListAsync(ct);
    }

    public Task<List<string>> ObtenerReservasConPagoVigenteAsync(string usuario, CancellationToken ct)
    {
        return _pagos
            .Where(p => p.Usuario == usuario && p.Estado != PagoEstado.Rechazado)
            .Select(p => p.IdReserva)
            .Distinct()
            .ToListAsync(ct);
    }

    public async Task AgregarAsync(Pago pago, CancellationToken ct)
    {
        _pagos.Add(pago);
        await bd.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Pago pago, CancellationToken ct)
    {
        _pagos.Update(pago);
        await bd.SaveChangesAsync(ct);
    }
}
