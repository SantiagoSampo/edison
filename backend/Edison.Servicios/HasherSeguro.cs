using System.Security.Cryptography;

namespace Edison.Servicios;

public static class HasherSeguro
{
    private const int BytesSal = 16;
    private const int BytesHash = 32;
    private const int Iteraciones = 600_000;

    public static string Hash(string contra)
    {
        byte[] sal = RandomNumberGenerator.GetBytes(BytesSal);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            contra,
            sal,
            Iteraciones,
            HashAlgorithmName.SHA512,
            BytesHash);

        return $"PBKDF2-SHA512:{Iteraciones}:{Convert.ToBase64String(sal)}:{Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string contra, string hash)
    {
        string[] partes = hash.Split(':');

        if (partes is not ["PBKDF2-SHA512", _, _, _])
        {
            return false;
        }

        if (!int.TryParse(partes[1], out int iteraciones))
        {
            return false;
        }

        byte[] sal = Convert.FromBase64String(partes[2]);
        byte[] hashEsperado = Convert.FromBase64String(partes[3]);

        byte[] hashDeContra = Rfc2898DeriveBytes.Pbkdf2(
            contra,
            sal,
            iteraciones,
            HashAlgorithmName.SHA512,
            hashEsperado.Length);

        return CryptographicOperations.FixedTimeEquals(hashDeContra, hashEsperado);
    }
}
