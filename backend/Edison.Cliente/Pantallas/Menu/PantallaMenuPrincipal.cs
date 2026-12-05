using Edison.Cliente.Pantallas.Administracion;
using Edison.Cliente.Pantallas.Auth;
using Edison.Cliente.Pantallas.Catalogo;
using Edison.Cliente.Pantallas.Usuario;
using Edison.Comun;

namespace Edison.Cliente.Pantallas.Menu;

public class PantallaMenuPrincipal(ContextoAplicacion ctx) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;

    public Task<IPantalla?> MostrarAsync()
    {
        if (!_ctx.SesionIniciada)
        {
            return Task.FromResult<IPantalla?>(new PantallaLogin(_ctx));
        }

        Consola.ImprimirEncabezado($"BIENVENIDO A EDISON: {_ctx.Usuario}");

        Consola.ImprimirSubencabezado("GESTIÓN DE CATÁLOGO");
        Consola.Imprimir("1. Buscar y Filtrar Vehículos");
        Consola.Imprimir("2. Alta de Modelo de Vehículo");
        Consola.Imprimir("3. Modificar / Eliminar Modelo");
        Consola.Imprimir("");

        Consola.ImprimirSubencabezado("GESTIÓN DE RESERVAS");
        Consola.Imprimir("4. Consultar Mis Reservas");
        Consola.Imprimir("");

        Consola.ImprimirSubencabezado("PERFIL");
        Consola.Imprimir("5. Historial de Actividades");
        Consola.Imprimir("6. Cerrar Sesión");
        Consola.ImprimirSeparador();

        int? opcion = Consola.PedirEntero(Consola.MensajeSeleccionarOpcion);
        Consola.Imprimir("");

        switch (opcion)
        {
            case 1:
                return Task.FromResult<IPantalla?>(new PantallaCatalogo(_ctx));
            case 2:
                return Task.FromResult<IPantalla?>(new PantallaCrearModelo(_ctx));
            case 3:
                return Task.FromResult<IPantalla?>(new PantallaEditarModelo(_ctx));
            case 4:
                return Task.FromResult<IPantalla?>(new PantallaReservas(_ctx));
            case 5:
                return Task.FromResult<IPantalla?>(new PantallaHistorial(_ctx));
            case 6:
                _ctx.CerrarSesion();
                return Task.FromResult<IPantalla?>(this);
            default:
                Consola.Error(Consola.ErrorOpcionInvalida);
                return Task.FromResult<IPantalla?>(this);
        }
    }
}
