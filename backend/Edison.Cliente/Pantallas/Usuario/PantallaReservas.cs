using System.Globalization;
using Edison.Cliente.Pantallas.Auth;
using Edison.Cliente.Pantallas.Menu;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.Cliente.Pantallas.Usuario;

public class PantallaReservas(
    ContextoAplicacion ctx) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;

    public async Task<IPantalla?> MostrarAsync()
    {
        if (!_ctx.SesionIniciada)
        {
            return new PantallaLogin(_ctx);
        }

        Consola.ImprimirEncabezado("ESTADO DE MIS RESERVAS");
        await MostrarReservasAsync();

        Consola.Imprimir("");
        Consola.Imprimir("1. Cancelar una reserva");
        Consola.Imprimir("2. Actualizar listado");
        Consola.Imprimir("3. Descargar comprobante");
        Consola.Imprimir("4. Volver al menú principal");
        Consola.ImprimirSeparador();

        int? opcion = Consola.PedirEntero(Consola.MensajeSeleccionarOpcion);

        return opcion switch
        {
            1 => await CancelarReservaAsync(),
            2 => this,
            3 => await DescargarComprobanteAsync(),
            4 => new PantallaMenuPrincipal(_ctx),
            _ => OpcionInvalida()
        };
    }

    private async Task MostrarReservasAsync()
    {
        try
        {
            List<ReservaDto> reservas = await _ctx.Cliente.ObtenerReservasAsync();

            if (reservas.Count == 0)
            {
                Consola.Info("No existen reservas.");
                return;
            }

            Consola.ImprimirTabla([
                ["ID", .. reservas.Select(r => r.Id)],
                ["CREADA", .. reservas.Select(r =>
                    r.FechaYHoraCreacion
                        .ToLocalTime()
                        .ToString("g"))],
                ["MODELO", .. reservas.Select(r => r.ModeloNombre)],
                ["CANTIDAD", .. reservas.Select(r => r.Cantidad.ToString())],
                ["PRECIO UNIT.", .. reservas.Select(r =>
                    r.PrecioUnitario.ToString("C", CultureInfo.GetCultureInfo("en-US")))],
                ["ESTADO", .. reservas.Select(r => r.ReservaEstado.ToString())],
                ["ÚLTIMA ACT.", .. reservas.Select(r => r.FechaYHoraUltimaActualizacion
                            .ToLocalTime()
                            .ToString("g"))]
            ]);
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }
    }

    private async Task<IPantalla> CancelarReservaAsync()
    {
        string id = Consola.PedirTexto("ID de la reserva");

        if (!Consola.PreguntaSiNo("¿Confirma cancelar la reserva?"))
        {
            return this;
        }

        try
        {
            await _ctx.Cliente.CancelarReservaAsync(id);
            Consola.Exito("Reserva cancelada correctamente.");
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }

        return this;
    }

    private async Task<IPantalla> DescargarComprobanteAsync()
    {
        string id = Consola.PedirTexto("ID de la reserva confirmada");
        string carpeta = Consola.PedirTexto(
            "Carpeta de destino",
            _ctx.DirectorioDescargas);

        try
        {
            if (!Guid.TryParseExact(id, "N", out Guid idReserva))
            {
                throw new ArgumentException("El identificador de la reserva no es válido.");
            }

            string ruta = Path.Combine(carpeta, $"reserva_{idReserva:N}.pdf");

            await _ctx.Cliente.DescargarComprobanteAsync(id, ruta);
            Consola.Exito($"Comprobante guardado en: {ruta}");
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
