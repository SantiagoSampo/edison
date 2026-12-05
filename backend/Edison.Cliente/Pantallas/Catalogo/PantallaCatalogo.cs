using System.Globalization;
using Edison.Cliente.Pantallas.Auth;
using Edison.Cliente.Pantallas.Menu;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.Cliente.Pantallas.Catalogo;

public class PantallaCatalogo(ContextoAplicacion ctx) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;

    private string? _nombre;
    private double? _precioMaximo;
    private uint? _unidadesDisponiblesMinimas;

    private List<ModeloDto> _modelos = [];

    public async Task<IPantalla?> MostrarAsync()
    {
        if (!_ctx.SesionIniciada)
        {
            return new PantallaLogin(_ctx);
        }

        Consola.ImprimirEncabezado("CATÁLOGO Y BÚSQUEDA DE VEHÍCULOS");
        await CargarCatalogoAsync();
        MostrarFiltrosActivos();
        MostrarCatalogo();

        Consola.Imprimir("");
        Consola.Imprimir("1. Filtrar por nombre");
        Consola.Imprimir("2. Filtrar por precio máximo");
        Consola.Imprimir("3. Mostrar solamente disponibles");
        Consola.Imprimir("4. Limpiar filtros");
        Consola.Imprimir("5. Ver detalles");
        Consola.Imprimir("6. Volver al menú principal");
        Consola.ImprimirSeparador();

        int? opcion = Consola.PedirEntero(Consola.MensajeSeleccionarOpcion);

        return opcion switch
        {
            1 => FiltrarPorNombre(),
            2 => FiltrarPorPrecioMaximo(),
            3 => FiltrarPorDisponibilidad(),
            4 => LimpiarFiltros(),
            5 => await VerDetallesAsync(),
            6 => new PantallaMenuPrincipal(_ctx),
            _ => OpcionInvalida()
        };
    }

    private async Task CargarCatalogoAsync()
    {
        try
        {
            _modelos = await _ctx.Cliente.ObtenerModelosAsync(
                nombre: _nombre,
                precioMaximo: _precioMaximo,
                unidadesDisponiblesMinimas: _unidadesDisponiblesMinimas);
        }
        catch (Exception e)
        {
            _modelos = [];
            Consola.Error(e.Message);
        }
    }

    private void MostrarCatalogo()
    {
        if (_modelos.Count == 0)
        {
            Consola.Info("No se encontraron modelos.");
            return;
        }

        CultureInfo cultura = new("es-UY");

        Consola.ImprimirTabla([
            ["MODELO", .. _modelos.Select(m => m.Nombre)],
            ["PRECIO", .. _modelos.Select(m => m.Precio.ToString("C", cultura))],
            ["STOCK", .. _modelos.Select(m => m.Stock.ToString())],
            ["DISPONIBLES", .. _modelos.Select(m => m.UnidadesDisponibles.ToString())]
        ]);
    }

    private IPantalla FiltrarPorNombre()
    {
        string nombre = Consola.PedirTexto("Nombre del modelo");
        _nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre;
        return this;
    }

    private IPantalla FiltrarPorPrecioMaximo()
    {
        double? precio = Consola.PedirReal("Precio máximo");

        if (precio is null || !double.IsFinite(precio.Value) || precio <= 0)
        {
            Consola.Error("El precio debe ser mayor a cero.");
            return this;
        }

        _precioMaximo = precio.Value;
        return this;
    }

    private IPantalla FiltrarPorDisponibilidad()
    {
        _unidadesDisponiblesMinimas = 1;
        return this;
    }

    private IPantalla LimpiarFiltros()
    {
        _nombre = null;
        _precioMaximo = null;
        _unidadesDisponiblesMinimas = null;
        return this;
    }

    private async Task<IPantalla> VerDetallesAsync()
    {
        string nombre = Consola.PedirTexto("Nombre exacto del modelo");

        try
        {
            ModeloDto modelo = await _ctx.Cliente.ObtenerModeloAsync(nombre);
            return new PantallaDetalle(_ctx, modelo);
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
            return this;
        }
    }

    private void MostrarFiltrosActivos()
    {
        List<string> filtros = [];

        if (_nombre != null)
        {
            filtros.Add($"Nombre: {_nombre}");
        }

        if (_precioMaximo.HasValue)
        {
            filtros.Add($"Precio máximo: {_precioMaximo}");
        }

        if (_unidadesDisponiblesMinimas.HasValue)
        {
            filtros.Add("Solo disponibles");
        }

        Consola.Info(
            filtros.Count == 0
                ? "Filtros activos: Ninguno"
                : $"Filtros activos: {string.Join(", ", filtros)}");
    }

    private IPantalla OpcionInvalida()
    {
        Consola.Error(Consola.ErrorOpcionInvalida);
        return this;
    }
}
