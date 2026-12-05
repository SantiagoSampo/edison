using Edison.Comun;
using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Edison.Eventos;

namespace Edison.Servicios;

public class ServicioModelos(
    IRepositorioModelos repositorioModelos,
    IRepositorioReservas repositorioReservas,
    IRepositorioImagenesModelo repositorioImagenesModelo,
    ServicioAuditoria servicioAuditoria,
    IPublicadorEventos publicadorEventos)
{
    private readonly IRepositorioModelos _repositorioModelos = repositorioModelos;
    private readonly IRepositorioReservas _repositorioReservas = repositorioReservas;
    private readonly IRepositorioImagenesModelo _repositorioImagenesModelo = repositorioImagenesModelo;
    private readonly ServicioAuditoria _servicioAuditoria = servicioAuditoria;
    private readonly IPublicadorEventos _publicadorEventos = publicadorEventos;

    public async Task AltaModeloAsync(Usuario creador,
        string nombre,
        string descripcion,
        double precio,
        DateTime fechaEntrega,
        uint stockInicial,
        CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            if (await _repositorioModelos.ExisteAsync(nombre, ct))
            {
                throw new ArgumentException("Ya existe un modelo con ese nombre.");
            }

            Modelo modelo = new(creador, nombre, descripcion, precio, fechaEntrega, stockInicial, null);
            await _repositorioModelos.AgregarAsync(modelo, ct);

            await _servicioAuditoria.RegistrarAccionAsync(
                creador,
                EntradaAuditoriaAccion.CreacionModelo,
                "Modelo",
                modelo.Nombre,
                $"Se creó el modelo {modelo.Nombre}",
                ct);

            _publicadorEventos.Publicar(ClavesDeRuteo.ModeloCreado, await CrearEventoModeloAsync(modelo, ct));
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task ModificarModeloAsync(Usuario usuarioActual,
        string nombre,
        string descripcion,
        double precio,
        DateTime fechaEntrega,
        uint stock,
        Imagen? imagen,
        CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            await ModificarModeloSinLockAsync(usuarioActual, nombre, descripcion, precio, fechaEntrega, stock, imagen, ct);
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    internal async Task ModificarModeloSinLockAsync(Usuario usuarioActual,
        string nombre,
        string descripcion,
        double precio,
        DateTime fechaEntrega,
        uint stock,
        Imagen? imagen,
        CancellationToken ct)
    {
        Modelo modelo = await ObtenerModeloExistenteSinLockAsync(nombre, ct);

        if (modelo.Creador.Nombre != usuarioActual.Nombre)
        {
            throw new Exception("Solo el creador del modelo puede modificarlo.");
        }

        if (await ObtenerUnidadesDisponiblesSinLockAsync(modelo, ct) == 0)
        {
            throw new Exception("No se puede modificar un modelo sin unidades disponibles.");
        }

        uint unidadesReservadasActivas = await ObtenerUnidadesReservadasActivasAsync(modelo, ct);

        if (stock <= unidadesReservadasActivas)
        {
            throw new Exception("El stock debe ser mayor a la cantidad de reservas activas existentes.");
        }

        _ = new Modelo(
            modelo.Creador,
            modelo.Nombre,
            descripcion,
            precio,
            fechaEntrega,
            stock,
            imagen);

        modelo.Descripcion = descripcion;
        modelo.Precio = precio;
        modelo.FechaEntrega = fechaEntrega;
        modelo.Stock = stock;
        modelo.Imagen = imagen;

        await _repositorioModelos.ActualizarAsync(modelo, ct);

        await _servicioAuditoria.RegistrarAccionAsync(
            usuarioActual,
            EntradaAuditoriaAccion.ModificacionModelo,
            "Modelo",
            modelo.Nombre,
            $"Se modificó el modelo {modelo.Nombre}.",
            ct);

        _publicadorEventos.Publicar(ClavesDeRuteo.ModeloModificado, await CrearEventoModeloAsync(modelo, ct));
    }

    public async Task EliminarModeloAsync(Usuario usuarioActual, string nombre, CancellationToken ct = default)
    {
        string? idImagen;

        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            Modelo modelo = await ObtenerModeloExistenteSinLockAsync(nombre, ct);

            if (modelo.Creador.Nombre != usuarioActual.Nombre)
            {
                throw new Exception("Solo el creador del modelo puede eliminarlo.");
            }

            if (await TieneReservasActivasAsync(modelo, ct))
            {
                throw new Exception("No se puede eliminar un modelo con reservas activas.");
            }

            idImagen = modelo.Imagen?.Id;

            await _repositorioModelos.EliminarAsync(nombre, ct);

            await _servicioAuditoria.RegistrarAccionAsync(
                usuarioActual,
                EntradaAuditoriaAccion.EliminacionModelo,
                "Modelo",
                modelo.Nombre,
                $"Se eliminó el modelo {modelo.Nombre}.",
                ct);

            _publicadorEventos.Publicar(ClavesDeRuteo.ModeloEliminado, new ModeloEliminadoEvento(modelo.Nombre));
        }
        finally
        {
            Candados.StockYReservas.Release();
        }

        if (idImagen is not null)
        {
            await LimpiarImagenAsync(idImagen);
        }
    }

    internal async Task LimpiarImagenAsync(string idImagen)
    {
        string? ruta;

        await Candados.ImagenesModelos.WaitAsync(CancellationToken.None);
        try
        {
            ruta = await _repositorioImagenesModelo.EliminarAsync(idImagen, CancellationToken.None);
        }
        finally
        {
            Candados.ImagenesModelos.Release();
        }

        if (ruta is null)
        {
            return;
        }

        try
        {
            File.Delete(ruta);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Consola.Error($"No se pudo borrar el archivo de la imagen {idImagen} ({ruta}): {e}");
        }
    }

    public async Task<Modelo> ConsultarModeloAsync(string nombre, CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            return await ObtenerModeloExistenteSinLockAsync(nombre, ct);
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task<List<Modelo>> BuscarModelosAsync(
        string? creador = null,
        string? nombre = null,
        uint? unidadesDisponiblesMinimas = null,
        double? precioMaximo = null,
        DateTime? fechaEntregaMaxima = null,
        CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            List<Modelo> modelos = await _repositorioModelos.BuscarAsync(creador,
                nombre,
                precioMaximo,
                fechaEntregaMaxima,
                ct);

            List<Modelo> resultado = [];
            foreach (Modelo modelo in modelos)
            {
                if (await CumpleFiltroDisponibilidadAsync(modelo, unidadesDisponiblesMinimas, ct))
                {
                    resultado.Add(modelo);
                }
            }

            return resultado;
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task<List<ModeloConDisponibilidad>> ObtenerCatalogoAsync(CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            List<Modelo> modelos = await _repositorioModelos.BuscarAsync(null, null, null, null, ct);

            List<ModeloConDisponibilidad> catalogo = [];
            foreach (Modelo modelo in modelos)
            {
                catalogo.Add(new ModeloConDisponibilidad(modelo, await ObtenerUnidadesDisponiblesSinLockAsync(modelo, ct)));
            }

            return catalogo;
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    private async Task<bool> CumpleFiltroDisponibilidadAsync(Modelo modelo, uint? unidadesDisponiblesMinimas,
        CancellationToken ct)
    {
        if (unidadesDisponiblesMinimas == null)
        {
            return true;
        }

        uint unidadesDisponibles = await ObtenerUnidadesDisponiblesSinLockAsync(modelo, ct);

        return unidadesDisponibles >= unidadesDisponiblesMinimas;
    }

    public async Task<uint> ObtenerUnidadesDisponiblesAsync(Modelo modelo, CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            return await ObtenerUnidadesDisponiblesSinLockAsync(modelo, ct);
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    internal async Task<uint> ObtenerUnidadesDisponiblesSinLockAsync(Modelo modelo, CancellationToken ct)
    {
        uint unidadesConfirmadas = await _repositorioReservas.ObtenerUnidadesConfirmadasAsync(modelo, ct);

        if (unidadesConfirmadas >= modelo.Stock)
        {
            return 0;
        }

        return modelo.Stock - unidadesConfirmadas;
    }

    internal async Task<Modelo> ObtenerModeloExistenteSinLockAsync(string nombre, CancellationToken ct)
    {
        Modelo? modelo = await _repositorioModelos.ObtenerAsync(nombre, ct);

        return modelo ?? throw new ArgumentNullException(nameof(modelo), "No existe un modelo con ese nombre.");
    }

    private async Task<bool> TieneReservasActivasAsync(Modelo modelo, CancellationToken ct)
    {
        List<Reserva> reservas = await _repositorioReservas.ObtenerPorModeloAsync(modelo, ct);

        return reservas.Exists(reserva =>
            reserva.ReservaEstado == ReservaEstado.Pendiente ||
            reserva.ReservaEstado == ReservaEstado.Confirmado);
    }

    private async Task<uint> ObtenerUnidadesReservadasActivasAsync(Modelo modelo, CancellationToken ct)
    {
        uint unidadesReservadas = 0;

        foreach (Reserva reserva in await _repositorioReservas.ObtenerPorModeloAsync(modelo, ct))
        {
            if (reserva.ReservaEstado == ReservaEstado.Pendiente ||
                reserva.ReservaEstado == ReservaEstado.Confirmado ||
                reserva.ReservaEstado == ReservaEstado.Vendido)
            {
                unidadesReservadas += reserva.Cantidad;
            }
        }

        return unidadesReservadas;
    }

    private async Task<ModeloEvento> CrearEventoModeloAsync(Modelo modelo, CancellationToken ct) => new(
        modelo.Nombre,
        modelo.Descripcion,
        modelo.Precio,
        modelo.Stock,
        await ObtenerUnidadesDisponiblesSinLockAsync(modelo, ct),
        modelo.FechaEntrega);
}
