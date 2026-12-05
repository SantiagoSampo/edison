using System.Net;
using System.Net.Sockets;
using Edison.Cliente.Config;
using Edison.Cliente.Pantallas;
using Edison.Cliente.Pantallas.Auth;
using Edison.Comun;

namespace Edison.Cliente;

sealed class Program
{
    static async Task Main()
    {
        IPAddress ipLocal = Configuracion.LeerIp(ClavesConfig.IpLocal);
        int puertoLocal = Configuracion.LeerInt(ClavesConfig.PuertoLocal, 0);

        string hostServidor = Configuracion.Leer(ClavesConfig.IpServidor, "127.0.0.1");
        IPAddress ipServidor;
        try
        {
            ipServidor = await ResolverServidorAsync(hostServidor);
        }
        catch (Exception e) when (e is SocketException or InvalidOperationException or ArgumentException)
        {
            Consola.Error($"No se pudo resolver el servidor '{hostServidor}': {e.Message}");
            Environment.ExitCode = 1;
            return;
        }
        int puertoServidor = Configuracion.LeerInt(ClavesConfig.PuertoServidor, 8082);

        IPEndPoint local = new(ipLocal, puertoLocal);
        IPEndPoint remoto = new(ipServidor, puertoServidor);

        Consola.Info("Conectando con el servidor...");

        int maxReintentos = Configuracion.LeerInt(ClavesConfig.MaximosReintentosDeConexion, 3);

        using ClienteEdison? cliente = await ConectarConServidorAsync(local, remoto, maxReintentos);

        if (cliente == null)
        {
            Consola.Error("No se pudo conectar con el servidor.");
            Environment.Exit(1);
        }

        string directorioDescargas = Path.GetFullPath(Configuracion.Leer(ClavesConfig.CarpetaDescargas,
            Environment.CurrentDirectory));

        ContextoAplicacion ctx = new(cliente, directorioDescargas);
        IPantalla? pantallaActual = new PantallaLogin(ctx);

        while (pantallaActual != null)
        {
            pantallaActual = await pantallaActual.MostrarAsync();
        }
    }

    private static async Task<IPAddress> ResolverServidorAsync(string host)
    {
        if (IPAddress.TryParse(host, out IPAddress? ip))
        {
            return ip.AddressFamily == AddressFamily.InterNetwork
                ? ip
                : throw new InvalidOperationException("Se requiere una dirección IPv4.");
        }

        IPAddress[] direcciones = await Dns.GetHostAddressesAsync(host);
        return direcciones.FirstOrDefault(direccion => direccion.AddressFamily == AddressFamily.InterNetwork)
               ?? throw new InvalidOperationException("El nombre no tiene una dirección IPv4 asociada.");
    }

    private static async Task<ClienteEdison?> ConectarConServidorAsync(IPEndPoint local, IPEndPoint remoto, int reintentos = 3)
    {
        for (int i = 0; i <= reintentos; i++)
        {
            if (i > 0)
            {
                Consola.Info($"Reintentando... ({i}/{reintentos})");
            }
            try
            {
                ClienteEdison cliente = new(local, remoto);
                await cliente.ConectarAsync();
                Consola.Exito("Conexión establecida con el servidor.");
                return cliente;
            }
            catch (SocketException)
            {
                Consola.Error($"No se pudo conectar con el servidor " + $"{remoto.Address}:{remoto.Port}.");

                Consola.Pausa(i == reintentos
                    ? "Presione cualquier tecla para salir..."
                    : "Presione cualquier tecla para reintentar...");
                Console.WriteLine();
            }
        }

        return null;
    }
}
