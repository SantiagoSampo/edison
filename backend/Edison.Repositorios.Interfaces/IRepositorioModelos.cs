using Edison.Dominio;

namespace Edison.Repositorios.Interfaces;

public interface IRepositorioModelos
{
    Task<bool> ExisteAsync(string nombre, CancellationToken ct = default);
    Task<Modelo?> ObtenerAsync(string nombre, CancellationToken ct = default);
    Task<List<Modelo>> BuscarAsync(string? creador, string? nombre, double? precioMaximo, DateTime? fechaEntregaMaxima,
        CancellationToken ct = default);
    Task AgregarAsync(Modelo modelo, CancellationToken ct = default);
    Task ActualizarAsync(Modelo modelo, CancellationToken ct = default);
    Task EliminarAsync(string nombre, CancellationToken ct = default);
}
