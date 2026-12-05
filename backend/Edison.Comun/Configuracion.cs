using System.Net;

namespace Edison.Comun;

public static class Configuracion
{
    public static string Leer(string clave, string? valorPorDefecto = null)
    {
        string? valor = ObtenerVariable(clave);
        bool mal = string.IsNullOrWhiteSpace(valor);

        if (mal && valorPorDefecto == null)
        {
            throw new KeyNotFoundException(
                $"La clave de configuración '{clave}' no esta definida.");
        }

        return (mal ? valorPorDefecto : valor)!;
    }

    public static int LeerInt(string clave, int valorPorDefecto)
    {
        return (int)IntentarLeer(clave, ParsearInt, valorPorDefecto)!;

        int? ParsearInt(string entero) => int.TryParse(entero, out int res) ? res : null;
    }

    public static IPAddress LeerIp(string clave, string valorPorDefecto = "127.0.0.1")
    {
        return IntentarLeer(clave, ParsearIp, IPAddress.Parse(valorPorDefecto));

        IPAddress? ParsearIp(string ip)
        {
            _ = IPAddress.TryParse(ip, out IPAddress? result);
            return result;
        }
    }

    private static T IntentarLeer<T>(string clave, Func<string, T?> deString, T valorPorDefecto)
    {
        string? valorString = ObtenerVariable(clave);
        if (string.IsNullOrWhiteSpace(valorString))
        {
            return valorPorDefecto;
        }

        return deString.Invoke(valorString) ?? valorPorDefecto;
    }

    private static string? ObtenerVariable(string clave)
    {
        return Environment.GetEnvironmentVariable(clave);
    }
}
