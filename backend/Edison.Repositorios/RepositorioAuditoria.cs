using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioAuditoria(DbContext bd) : IRepositorioAuditoria
{
    private readonly DbSet<EntradaAuditoria> _entradas = bd.Set<EntradaAuditoria>();

    public async Task AgregarAsync(EntradaAuditoria entradaAuditoria, CancellationToken ct = default)
    {
        await _entradas.AddAsync(entradaAuditoria, ct);
        await bd.SaveChangesAsync(ct);
    }

    public Task<List<EntradaAuditoria>> ObtenerPorUsuarioAsync(Usuario usuario, CancellationToken ct = default)
    {
        return _entradas
            .Where(entrada => entrada.Actor.Nombre.Equals(usuario.Nombre, StringComparison.OrdinalIgnoreCase))
            .ToListAsync(ct);
    }
}
