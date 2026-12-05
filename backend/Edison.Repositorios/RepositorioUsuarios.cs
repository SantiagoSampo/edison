using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioUsuarios(DbContext bd) : IRepositorioUsuarios
{
    private readonly DbSet<Usuario> _usuarios = bd.Set<Usuario>();

    public Task<bool> ExisteAsync(string nombre, CancellationToken ct = default)
    {
        return _usuarios.AnyAsync(u => u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase), ct);
    }

    public async Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
    {
        await _usuarios.AddAsync(usuario, ct);
        await bd.SaveChangesAsync(ct);
    }

    public Task<Usuario?> ObtenerAsync(string nombre, CancellationToken ct = default)
    {
        return _usuarios.FirstOrDefaultAsync(u => u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase), ct);
    }
}
