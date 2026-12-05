using Edison.Cliente.Pantallas.Menu;
using Edison.Comun;

namespace Edison.Cliente.Pantallas.Auth;

public class PantallaLogin(ContextoAplicacion ctx) : IPantalla
{
    private readonly ContextoAplicacion _ctx = ctx;

    public async Task<IPantalla?> MostrarAsync()
    {
        if (_ctx.SesionIniciada)
        {
            return new PantallaMenuPrincipal(_ctx);
        }

        Consola.ImprimirEncabezado("SISTEMA EDISON - CLIENTE");
        Consola.Imprimir("1. Iniciar Sesión");
        Consola.Imprimir("2. Crear Cuenta");
        Consola.Imprimir("3. Salir");
        Consola.ImprimirSeparador();

        int? opcion = Consola.PedirEntero(
            Consola.MensajeSeleccionarOpcion);
        Consola.Imprimir("");

        return opcion switch
        {
            1 => await IniciarSesionAsync(),
            2 => await CrearCuentaAsync(),
            3 => null,
            _ => OpcionInvalida()
        };
    }

    private async Task<IPantalla> IniciarSesionAsync()
    {
        string usuario = Consola.PedirTexto("Usuario");
        string contra = Consola.PedirPrivado("Contraseña");

        try
        {
            await _ctx.IniciarSesionAsync(usuario, contra);
            Consola.Exito("Sesión iniciada correctamente.");
        }
        catch (Exception e)
        {
            Consola.Error(e.Message);
        }

        return this;
    }

    private async Task<IPantalla> CrearCuentaAsync()
    {
        string usuario = Consola.PedirTexto("Usuario");
        string contra = Consola.PedirPrivado("Contraseña");

        try
        {
            await _ctx.Cliente.RegistrarUsuarioAsync(usuario, contra);
            Consola.Exito("Usuario creado correctamente.");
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
