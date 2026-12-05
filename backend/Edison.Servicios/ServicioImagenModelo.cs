using Edison.Dominio;
using Edison.Repositorios.Interfaces;

namespace Edison.Servicios;

public class ServicioImagenModelo(IRepositorioImagenesModelo repositorioImagenesModelo, ServicioModelos servicioModelos)
{
    private readonly ServicioModelos _servicioModelos = servicioModelos;
    private readonly IRepositorioImagenesModelo _repositorioImagenesModelo = repositorioImagenesModelo;

    public async Task ConfigurarImagenAsync(Usuario usuarioActual, string nombreModelo, string extension,
        string rutaTemporal, CancellationToken ct = default)
    {
        Imagen imagen = new(Guid.NewGuid().ToString("N"), extension);
        Imagen? imagenAnterior = null;
        string ruta;

        await Candados.ImagenesModelos.WaitAsync(ct);
        try
        {
            await _repositorioImagenesModelo.AgregarAsync(imagen, ct);
            ruta = await _repositorioImagenesModelo.ObtenerAsync(imagen.Id, ct);
        }
        finally
        {
            Candados.ImagenesModelos.Release();
        }

        try
        {
            File.Move(rutaTemporal, ruta);

            await Candados.StockYReservas.WaitAsync(ct);
            try
            {
                Modelo modelo = await _servicioModelos.ObtenerModeloExistenteSinLockAsync(nombreModelo, ct);
                imagenAnterior = modelo.Imagen;

                await _servicioModelos.ModificarModeloSinLockAsync(
                    usuarioActual,
                    modelo.Nombre,
                    modelo.Descripcion,
                    modelo.Precio,
                    modelo.FechaEntrega,
                    modelo.Stock,
                    imagen,
                    ct);
            }
            finally
            {
                Candados.StockYReservas.Release();
            }
        }
        catch
        {
            await _servicioModelos.LimpiarImagenAsync(imagen.Id);
            throw;
        }

        if (imagenAnterior != null)
        {
            await _servicioModelos.LimpiarImagenAsync(imagenAnterior.Id);
        }
    }

    public async Task<string> ObtenerImagenAsync(Modelo modelo, CancellationToken ct = default)
    {
        await Candados.ImagenesModelos.WaitAsync(ct);
        try
        {
            return await _repositorioImagenesModelo.ObtenerAsync(modelo.Imagen!.Id, ct);
        }
        finally
        {
            Candados.ImagenesModelos.Release();
        }
    }

    public async Task EliminarImagenAsync(Usuario usuarioActual, Modelo modelo, CancellationToken ct = default)
    {
        if (modelo.Creador.Nombre != usuarioActual.Nombre)
        {
            throw new Exception("Solo el creador del modelo puede modificar su imagen.");
        }

        string idImagen;

        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            if (modelo.Imagen is null)
            {
                return;
            }

            idImagen = modelo.Imagen.Id;

            await _servicioModelos.ModificarModeloSinLockAsync(
                usuarioActual,
                modelo.Nombre,
                modelo.Descripcion,
                modelo.Precio,
                modelo.FechaEntrega,
                modelo.Stock,
                null,
                ct);
        }
        finally
        {
            Candados.StockYReservas.Release();
        }

        await _servicioModelos.LimpiarImagenAsync(idImagen);
    }
}
