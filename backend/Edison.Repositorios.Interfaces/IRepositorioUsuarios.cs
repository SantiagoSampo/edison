using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioUsuarios
{
    public Task<bool> ExisteAsync(string nombre, CancellationToken ct = default);
    public Task AgregarAsync(Usuario usuario, CancellationToken ct = default);
    Task<Usuario?> ObtenerAsync(string nombre, CancellationToken ct = default);
}
