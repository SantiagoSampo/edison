using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioModelos(DbContext bd) : IRepositorioModelos
{
    private readonly DbSet<Modelo> _modelos = bd.Set<Modelo>();

    public Task<bool> ExisteAsync(string nombre, CancellationToken ct = default)
    {
        return _modelos.AnyAsync(m => m.Nombre == nombre, ct);
    }

    public Task<Modelo?> ObtenerAsync(string nombre, CancellationToken ct = default)
    {
        return _modelos.FirstOrDefaultAsync(m => m.Nombre == nombre, ct);
    }

    public Task<List<Modelo>> BuscarAsync(
        string? creador,
        string? nombre,
        double? precioMaximo,
        DateTime? fechaEntregaMaxima,
        CancellationToken ct = default)
    {
        return _modelos.AsQueryable()
            .Where(m => string.IsNullOrWhiteSpace(creador) || m.Creador.Nombre.Equals(creador))
            .Where(m => string.IsNullOrWhiteSpace(nombre) ||
                        m.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
            .Where(m => precioMaximo == null || m.Precio <= precioMaximo)
            .Where(m => fechaEntregaMaxima == null || m.FechaEntrega <= fechaEntregaMaxima)
            .ToListAsync(ct);
    }

    public async Task AgregarAsync(Modelo modelo, CancellationToken ct = default)
    {
        await _modelos.AddAsync(modelo, ct);
        await bd.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Modelo modelo, CancellationToken ct = default)
    {
        _modelos.Update(modelo);
        await bd.SaveChangesAsync(ct);
    }

    public async Task EliminarAsync(string nombre, CancellationToken ct = default)
    {
        Modelo? modelo = await _modelos.FirstOrDefaultAsync(m => m.Nombre == nombre, ct);
        if (modelo != null)
        {
            _modelos.Remove(modelo);
            await bd.SaveChangesAsync(ct);
        }
    }
}
