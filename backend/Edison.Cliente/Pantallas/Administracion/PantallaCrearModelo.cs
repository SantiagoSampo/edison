using Edison.Cliente.Pantallas.Auth;
using Edison.Cliente.Pantallas.Menu;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.Cliente.Pantallas.Administracion;

public class PantallaCrearModelo(
    ContextoAplicacion ctx) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;

    public async Task<IPantalla?> MostrarAsync()
    {
        if (!_ctx.SesionIniciada)
        {
            return new PantallaLogin(_ctx);
        }

        Consola.ImprimirEncabezado("ALTA DE MODELO");

        if (!Consola.PreguntaSiNo("¿Desea continuar con el alta?", true))
        {
            return new PantallaMenuPrincipal(_ctx);
        }

        string nombre = Consola.PedirTexto("Ingrese Nombre del modelo (único)");
        string descripcion = Consola.PedirTexto("Ingrese Descripción");
        double? precio = Consola.PedirReal("Ingrese Precio (USD)");
        DateTime? fecha = Consola.PedirFecha("Ingrese Fecha de Entrega Prometida (DD/MM/AAAA)");
        int? stock = Consola.PedirEntero("Ingrese Stock Inicial");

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

        string? rutaImagen = null;

        if (Consola.PreguntaSiNo("¿Desea adjuntar una imagen?"))
        {
            rutaImagen = Consola.PedirTexto("Ruta de la imagen");
        }

        ModeloDto modelo = new(
            nombre,
            descripcion,
            precio.Value,
            fecha.Value,
            (uint)stock.Value,
            (uint)stock.Value,
            null);

        try
        {
            await _ctx.Cliente.CrearModeloAsync(modelo, null);
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
            return this;
        }

        if (!string.IsNullOrWhiteSpace(rutaImagen))
        {
            try
            {
                await _ctx.Cliente.AgregarImagenAsync(modelo.Nombre, rutaImagen);
            }
            catch (Exception e)
            {
                Consola.Error(e.Message);
                Consola.Exito("El modelo se creó correctamente, pero no se pudo agregar la imagen.");
                Consola.Info("Para agregar la imagen más adelante, ingresá a la opción de modificar modelo.");

                Consola.Pausa("Presione una tecla para continuar...");
                return new PantallaMenuPrincipal(_ctx);
            }
        }

        Consola.Exito("Modelo creado correctamente.");
        Consola.Pausa("Presione una tecla para continuar...");
        return new PantallaMenuPrincipal(_ctx);
    }
}
