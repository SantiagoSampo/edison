using System.Security.Cryptography;
using System.Text;

namespace Edison.Comun;

public static class Archivos
{
    public static string ObtenerNombreSeguro(string nombre, string extension)
    {


        HashSet<char> caracteresInvalidos = [.. Path.GetInvalidFileNameChars()];
        StringBuilder sb = new();
        foreach (char caracter in nombre)
        {
            sb.Append(caracteresInvalidos.Contains(caracter) ? '_' : caracter);
        }
        sb.Append('_');
        sb.Append(ObtenerHash(nombre));
        sb.Append('.');
        sb.Append(extension);
        return sb.ToString();
    }

    private static string ObtenerHash(string nombre)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(nombre));
        return Convert.ToHexString(hash);
    }
}
