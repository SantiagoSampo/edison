using System.Globalization;
using Edison.Cliente.Pantallas.Auth;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.Cliente.Pantallas.Catalogo;

public class PantallaDetalle(
    ContextoAplicacion ctx,
    ModeloDto modelo) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;
    private ModeloDto _modelo = modelo;
    private static readonly CultureInfo Cultura = new("es-UY");

    public async Task<IPantalla?> MostrarAsync()
    {
        if (!_ctx.SesionIniciada)
        {
            return new PantallaLogin(_ctx);
        }

        try
        {
            _modelo = await _ctx.Cliente.ObtenerModeloAsync(_modelo.Nombre);
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
            return new PantallaCatalogo(_ctx);
        }

        Consola.ImprimirEncabezado("DETALLE DEL VEHÍCULO");
        Consola.Imprimir($"Modelo: {_modelo.Nombre}");
        Consola.Imprimir($"Descripción: {_modelo.Descripcion}");
        Consola.Imprimir($"Precio: {_modelo.Precio.ToString("C", Cultura)}");
        Consola.Imprimir($"Stock: {_modelo.Stock}");
        Consola.Imprimir(
            $"Unidades disponibles: {_modelo.UnidadesDisponibles}");
        Consola.Imprimir(
            $"Unidades reservadas: " +
            $"{_modelo.Stock - _modelo.UnidadesDisponibles}");
        Consola.Imprimir(
            $"Fecha prometida de entrega: {_modelo.FechaEntrega.ToString("d", Cultura)}");
        Consola.Imprimir("");

        Consola.Imprimir("1. Solicitar reserva");
        Consola.Imprimir("2. Descargar imagen");
        Consola.Imprimir("3. Volver al catálogo");
        Consola.Imprimir("4. Actualizar detalle");
        Consola.ImprimirSeparador();

        int? opcion = Consola.PedirEntero(
            Consola.MensajeSeleccionarOpcion);

        return opcion switch
        {
            1 => await ReservarAsync(),
            2 => await DescargarImagenAsync(),
            3 => new PantallaCatalogo(_ctx),
            4 => this,
            _ => OpcionInvalida()
        };
    }

    private async Task<IPantalla> ReservarAsync()
    {
        int? cantidad = Consola.PedirEntero("Cantidad de unidades");

        if (cantidad is null or <= 0)
        {
            Consola.Error("La cantidad debe ser mayor a cero.");
            return this;
        }

        try
        {
            await _ctx.Cliente.CrearReservaAsync(
                _modelo.Nombre,
                (uint)cantidad.Value);

            Consola.Exito("Reserva solicitada correctamente.");
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }

        return this;
    }

    private async Task<IPantalla> DescargarImagenAsync()
    {
        if (_modelo.Imagen is null)
        {
            Consola.Error("El modelo no tiene una imagen asociada.");
            return this;
        }

        string carpeta = Consola.PedirTexto(
            "Carpeta de destino",
            _ctx.DirectorioDescargas);

        string ruta = Path.Combine(
            carpeta,
            Archivos.ObtenerNombreSeguro(_modelo.Imagen.Id, _modelo.Imagen.Extension));

        try
        {
            await _ctx.Cliente.DescargarImagenAsync(_modelo.Nombre, ruta);
            Consola.Exito($"Imagen guardada en: {ruta}");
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
