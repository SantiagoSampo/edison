using System.Globalization;
using Grpc.Core;

namespace Edison.ClienteAdministrativo.Pantallas;

internal static class Formato
{
    private static readonly CultureInfo Moneda = CultureInfo.GetCultureInfo("en-US");

    public static string Importe(string importe)
    {
        return decimal.TryParse(importe, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor)
            ? valor.ToString("C", Moneda)
            : importe;
    }

    public static string Error(RpcException e)
    {
        return e.StatusCode is StatusCode.Unavailable or StatusCode.DeadlineExceeded
            ? "El servidor de estadísticas no está disponible."
            : e.Status.Detail;
    }
}
