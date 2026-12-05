using Edison.Cliente.Pantallas.Auth;
using Edison.Cliente.Pantallas.Menu;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.Cliente.Pantallas.Administracion;

public class PantallaEditarModelo(
    ContextoAplicacion ctx) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;

    public async Task<IPantalla?> MostrarAsync()
    {
        if (!_ctx.SesionIniciada)
        {
            return new PantallaLogin(_ctx);
        }

        Consola.ImprimirEncabezado("GESTIÓN DE MODELOS");
        await MostrarModelosAsync();

        Consola.Imprimir("");
        Consola.Imprimir("1. Modificar modelo");
        Consola.Imprimir("2. Eliminar modelo");
        Consola.Imprimir("3. Volver al menú principal");
        Consola.ImprimirSeparador();

        int? opcion = Consola.PedirEntero(
            Consola.MensajeSeleccionarOpcion);

        return opcion switch
        {
            1 => await ModificarModeloAsync(),
            2 => await EliminarModeloAsync(),
            3 => new PantallaMenuPrincipal(_ctx),
            _ => OpcionInvalida()
        };
    }

    private async Task MostrarModelosAsync()
    {
        try
        {
            List<ModeloDto> modelos = await _ctx.Cliente
                .ObtenerModelosAsync(creador: _ctx.Usuario, unidadesDisponiblesMinimas: 1);

            if (modelos.Count == 0)
            {
                Consola.Info("No existen modelos.");
                return;
            }

            Consola.ImprimirTabla([
                ["MODELO", .. modelos.Select(m => m.Nombre)],
                ["PRECIO", .. modelos.Select(m => $"${m.Precio}")],
                ["STOCK", .. modelos.Select(m => m.Stock.ToString())],
                ["DISPONIBLES", .. modelos.Select(m => m.UnidadesDisponibles.ToString())]
            ]);
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }
    }

    private async Task<IPantalla> ModificarModeloAsync()
    {
        string nombre = Consola.PedirTexto("Nombre exacto del modelo");
        try
        {
            ModeloDto actual = await _ctx.Cliente.ObtenerModeloAsync(nombre);
            Consola.Info("Dejar en blanco para mantener los valores previos.");
            string descripcion = Consola.PedirTexto("Ingrese Descripción", actual.Descripcion);
            double? precio = Consola.PedirReal("Ingrese Precio (USD)", actual.Precio);
            DateTime? fecha = Consola.PedirFecha("Ingrese Fecha de Entrega Prometida (DD/MM/AAAA)", actual.FechaEntrega);
            int? stock = Consola.PedirEntero("Ingrese Stock", (int)actual.Stock);

            if (precio is null || !double.IsFinite(precio.Value) || precio <= 0)
            {
                Consola.Error("El precio debe ser mayor a cero.");
                return this;
            }

            if (stock is null or <= 0)
            {
                Consola.Error("El stock debe ser mayor a cero.");
                return this;
            }

            if (fecha is null)
            {
                Consola.Error("La fecha de entrega debe ser válida.");
                return this;
            }

            bool quitarImagen = false;
            string? rutaImagen = null;

            if (Consola.PreguntaSiNo("¿Desea reemplazar la imagen?"))
            {
                rutaImagen = Consola.PedirTexto("Ruta de la nueva imagen");
                if (string.IsNullOrWhiteSpace(rutaImagen))
                {
                    quitarImagen = true;
                }
            }

            ModeloDto modificado = actual with
            {
                Descripcion = descripcion,
                Precio = precio.Value,
                FechaEntrega = fecha.Value,
                Stock = (uint)stock.Value,
                Imagen = actual.Imagen
            };

            await _ctx.Cliente.ModificarModeloAsync(modificado, null);

            try
            {
                if (quitarImagen)
                {
                    await _ctx.Cliente.EliminarImagenAsync(nombre);
                }
                else if (!string.IsNullOrWhiteSpace(rutaImagen))
                {
                    await _ctx.Cliente.AgregarImagenAsync(nombre, rutaImagen);
                }
            }
            catch (Exception e)
            {
                Consola.Error(e.Message);
                Consola.Exito("El modelo se modificó correctamente, pero la imagen no pudo actualizarse.");
                Consola.Info("Para agregar o modificar la imagen, vuelva a ingresar a la opción de modificar modelo.");
                return this;
            }

            Consola.Exito("Modelo modificado correctamente.");
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }

        return this;
    }

    private async Task<IPantalla> EliminarModeloAsync()
    {
        string nombre = Consola.PedirTexto("Nombre exacto del modelo");

        if (!Consola.PreguntaSiNo($"¿Confirma eliminar '{nombre}'?"))
        {
            return this;
        }

        try
        {
            await _ctx.Cliente.EliminarModeloAsync(nombre);
            Consola.Exito("Modelo eliminado correctamente.");
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }

        return this;
    }

    private IPantalla OpcionInvalida()
    {
        Consola.Error(Consola.ErrorOpcionInvalida);
        return this;
    }
}
