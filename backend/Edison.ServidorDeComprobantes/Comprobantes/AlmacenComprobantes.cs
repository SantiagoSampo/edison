using Edison.ServidorDeComprobantes.Config;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Edison.ServidorDeComprobantes.Comprobantes;

public sealed class AlmacenComprobantes(OpcionesComprobantes opciones)
{
    public string Ruta(string idVenta)
    {
        if (!Guid.TryParseExact(idVenta, "N", out Guid id))
        {
            throw new ArgumentException($"El identificador de venta '{idVenta}' no es válido.");
        }

        return Path.Combine(opciones.Carpeta, $"venta_{id:N}.pdf");
    }

    public bool Existe(string idVenta) => File.Exists(Ruta(idVenta));

    public async Task<bool> GuardarAsync(string idVenta, IDocument documento, CancellationToken ct)
    {
        string rutaFinal = Ruta(idVenta);
        string rutaTemporal = Path.Combine(opciones.Carpeta, $"venta_{idVenta}_{Guid.NewGuid():N}.tmp");

        Directory.CreateDirectory(opciones.Carpeta);

        try
        {
            byte[] bytes = documento.GeneratePdf();
            await File.WriteAllBytesAsync(rutaTemporal, bytes, ct);

            try
            {
                File.Move(rutaTemporal, rutaFinal, overwrite: false);
                return true;
            }
            catch (IOException) when (File.Exists(rutaFinal))
            {
                return false;
            }
        }
        finally
        {
            if (File.Exists(rutaTemporal))
            {
                File.Delete(rutaTemporal);
            }
        }
    }
}
