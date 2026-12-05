using Edison.ClienteAdministrativo.Config;
using Edison.ClienteAdministrativo.Pantallas;
using Edison.Comun;
using Edison.Contratos.Grpc;
using Grpc.Core;
using Grpc.Net.Client;

namespace Edison.ClienteAdministrativo;

sealed class Program
{
    static async Task Main()
    {
        string direccion = Configuracion.Leer(ClavesConfig.DireccionEstadisticas, "http://localhost:8085");

        using GrpcChannel canal = GrpcChannel.ForAddress(direccion);
        Estadisticas.EstadisticasClient cliente = new(canal);

        await ProbarConexionAsync(cliente, direccion);

        IPantalla? pantalla = new PantallaMenu(cliente);
        while (pantalla != null)
        {
            pantalla = await pantalla.MostrarAsync();
        }
    }

    private static async Task ProbarConexionAsync(Estadisticas.EstadisticasClient cliente, string direccion)
    {
        try
        {
            RespuestaModelos modelos = await cliente.ObtenerModelosAsync(new SolicitudModelos());
            Consola.Exito($"Conectado al servidor de estadísticas ({direccion}): {modelos.Modelos.Count} modelo(s).");
        }
        catch (RpcException e)
        {
            Consola.Error($"No se pudo conectar al servidor de estadísticas ({direccion}): {e.Status.Detail}");
        }
    }
}
