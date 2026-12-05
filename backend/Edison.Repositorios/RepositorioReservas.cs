using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioReservas(DbContext bd, int segundosParaProcesarReserva) : IRepositorioReservas
{
    private readonly DbSet<Reserva> _reservas = bd.Set<Reserva>();

    public int SegundosParaProcesarReserva { get; } = segundosParaProcesarReserva;

    public async Task<Reserva?> ObtenerAsync(string id, CancellationToken ct = default)
    {
        return await _reservas.FindAsync([id], ct);
    }

    public Task<List<Reserva>> ObtenerPorModeloAsync(Modelo modelo, CancellationToken ct = default)
    {
        return _reservas
            .Where(reserva => reserva.Reservado.Nombre.Equals(modelo.Nombre, StringComparison.OrdinalIgnoreCase))
            .ToListAsync(ct);
    }

    public Task<List<Reserva>> ObtenerPorUsuarioAsync(Usuario usuario, CancellationToken ct = default)
    {
        return _reservas
            .Where(reserva => reserva.Reservante.Nombre.Equals(usuario.Nombre, StringComparison.OrdinalIgnoreCase))
            .ToListAsync(ct);
    }

    public Task<List<Reserva>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        return _reservas.ToListAsync(ct);
    }

    public async Task<uint> ObtenerUnidadesConfirmadasAsync(Modelo modelo, CancellationToken ct = default)
    {
        return (uint)await _reservas
            .Where(reserva =>
                reserva.Reservado.Nombre.Equals(modelo.Nombre, StringComparison.OrdinalIgnoreCase) &&
                (reserva.ReservaEstado == ReservaEstado.Confirmado ||
                 reserva.ReservaEstado == ReservaEstado.Vendido))
            .SumAsync(reserva => reserva.Cantidad, ct);
    }

    public async Task AgregarAsync(Reserva reserva, CancellationToken ct = default)
    {
        await _reservas.AddAsync(reserva, ct);
        await bd.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Reserva reserva, CancellationToken ct = default)
    {
        _reservas.Update(reserva);
        await bd.SaveChangesAsync(ct);
    }
}
