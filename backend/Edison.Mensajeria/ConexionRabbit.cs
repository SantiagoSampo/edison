using Edison.Comun;
using RabbitMQ.Client;

namespace Edison.Mensajeria;

public static class ConexionRabbit
{
    public static Task<IConnection> CrearAsync(OpcionesRabbit opciones, string nombreCliente, CancellationToken ct)
    {
        ConnectionFactory fabrica = new()
        {
            HostName = opciones.Host,
            Port = opciones.Puerto,
            UserName = opciones.Usuario,
            Password = opciones.Contra,
            AutomaticRecoveryEnabled = true,
            TopologyRecoveryEnabled = true
        };

        return fabrica.CreateConnectionAsync(nombreCliente, ct);
    }

    public static async Task CerrarAsync(IChannel? canal, IConnection? conexion)
    {
        try
        {
            if (canal != null)
            {
                await canal.DisposeAsync();
            }

            if (conexion != null)
            {
                await conexion.DisposeAsync();
            }
        }
        catch (Exception e)
        {
            Consola.Error($"No se pudo cerrar la conexión con RabbitMQ: {e.Message}");
        }
    }
}
