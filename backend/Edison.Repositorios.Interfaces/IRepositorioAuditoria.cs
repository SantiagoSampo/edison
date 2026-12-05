using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioAuditoria
{
    Task AgregarAsync(EntradaAuditoria entradaAuditoria, CancellationToken ct = default);
    Task<List<EntradaAuditoria>> ObtenerPorUsuarioAsync(Usuario usuario, CancellationToken ct = default);
}
