using Edison.Cliente.Pantallas.Auth;
using Edison.Cliente.Pantallas.Menu;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.Cliente.Pantallas.Usuario;

public class PantallaHistorial(
    ContextoAplicacion ctx) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;

    public async Task<IPantalla?> MostrarAsync()
    {
        if (!_ctx.SesionIniciada)
        {
            return new PantallaLogin(_ctx);
        }

        Consola.ImprimirEncabezado("HISTORIAL DE ACTIVIDADES");
        await MostrarActividadesAsync();
        Consola.Imprimir("");

        Consola.Pausa("Presione cualquier tecla para volver al menú...");

        return new PantallaMenuPrincipal(_ctx);
    }

    private async Task MostrarActividadesAsync()
    {
        try
        {
            List<EntradaAuditoriaDto> entradas = await _ctx.Cliente.ObtenerHistorialAsync();

            if (entradas.Count == 0)
            {
                Consola.Info("No existen actividades.");
                return;
            }

            Consola.ImprimirTabla([
                ["FECHA/HORA", .. entradas.Select(e => e.FechaYHora.ToLocalTime().ToString("g"))],
                ["ACCIÓN", .. entradas.Select(e => e.Accion.ToString())],
                ["ENTIDAD", .. entradas.Select(e => e.EntidadAfectada)],
                ["CONCEPTO", .. entradas.Select(e => e.Concepto)],
                ["DETALLES", .. entradas.Select(e => e.Detalles)]
            ]);
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }
    }
}
