using Edison.Comun;
using Edison.Contratos.Grpc;

namespace Edison.ClienteAdministrativo.Pantallas;

public sealed class PantallaMenu(Estadisticas.EstadisticasClient cliente) : IPantalla
{
    public Task<IPantalla?> MostrarAsync()
    {
        Consola.ImprimirEncabezado("EDISON: CLIENTE ADMINISTRATIVO");
        Consola.Imprimir("1. Seguir las estadísticas de un modelo en vivo");
        Consola.Imprimir("2. Consultar estadísticas generales");
        Consola.Imprimir("3. Salir");
        Consola.ImprimirSeparador();

        int? opcion = Consola.PedirEntero(Consola.MensajeSeleccionarOpcion);
        Consola.Imprimir("");

        switch (opcion)
        {
            case 1:
                return Task.FromResult<IPantalla?>(new PantallaModeloEnVivo(cliente, this));
            case 2:
                return Task.FromResult<IPantalla?>(new PantallaEstadisticasGenerales(cliente, this));
            case 3:
                return Task.FromResult<IPantalla?>(null);
            default:
                Consola.Error(Consola.ErrorOpcionInvalida);
                return Task.FromResult<IPantalla?>(this);
        }
    }
}
