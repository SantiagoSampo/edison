using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioImagenesModelo
{
    public Task AgregarAsync(Imagen imagen, CancellationToken ct = default);
    public Task<string> ObtenerAsync(string id, CancellationToken ct = default);
    public Task<string?> EliminarAsync(string id, CancellationToken ct = default);
}
