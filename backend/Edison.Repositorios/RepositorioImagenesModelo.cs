using Edison.Comun;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public class RepositorioImagenesModelo : IRepositorioImagenesModelo
{
    private readonly DbContext _bd;
    private readonly DbSet<Imagen> _imagenes;

    public RepositorioImagenesModelo(DbContext bd, string directorio)
    {
        _bd = bd;
        _imagenes = bd.Set<Imagen>();

        Directorio = directorio;
        if (!Directory.Exists(directorio))
        {
            Directory.CreateDirectory(directorio);
        }
    }

    private string Directorio { get; set; }

    private string Ruta(Imagen imagen)
    {
        return Path.Combine(Directorio,
            Archivos.ObtenerNombreSeguro(imagen.Id, imagen.Extension));
    }

    public async Task AgregarAsync(Imagen imagen, CancellationToken ct = default)
    {
        await _imagenes.AddAsync(imagen, ct);
        await _bd.SaveChangesAsync(ct);
    }

    public async Task<string> ObtenerAsync(string id, CancellationToken ct = default)
    {
        Imagen imagen = await _imagenes.FindAsync([id], ct)
                        ?? throw new InvalidOperationException("Imagen no encontrada");
        return Ruta(imagen);
    }

    public async Task<string?> EliminarAsync(string id, CancellationToken ct = default)
    {
        if (await _imagenes.FindAsync([id], ct) is not { } imagen)
        {
            return null;
        }

        string ruta = Ruta(imagen);
        _imagenes.Remove(imagen);
        await _bd.SaveChangesAsync(ct);
        return ruta;
    }
}
