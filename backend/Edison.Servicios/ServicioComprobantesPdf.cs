using Edison.Comun;
using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Servicios.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Edison.Servicios;

public class ServicioComprobantesPdf(ServicioImagenModelo servicioImagenModelo, string carpeta) : IServicioComprobantes
{
    private readonly ServicioImagenModelo _servicioImagenModelo = servicioImagenModelo;
    private readonly string _carpeta = carpeta;

    static ServicioComprobantesPdf()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public string Obtener(string idReserva)
    {
        if (!Guid.TryParseExact(idReserva, "N", out Guid id))
        {
            throw new ArgumentException("El identificador de la reserva no es válido.");
        }

        string ruta = Path.Combine(_carpeta, $"reserva_{id:N}.pdf");

        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException(
                "El comprobante no está disponible. Puede que aún se esté generando o que haya sido renombrado o eliminado.");
        }

        return ruta;
    }

    public async Task GuardarAsync(Reserva reserva, CancellationToken ct = default)
    {
        if (reserva.ReservaEstado != ReservaEstado.Confirmado)
        {
            throw new InvalidOperationException("Solo se puede generar el comprobante de una reserva confirmada.");
        }

        if (!Guid.TryParseExact(reserva.Id, "N", out Guid id))
        {
            throw new InvalidOperationException("El identificador de la reserva no es válido.");
        }

        Directory.CreateDirectory(_carpeta);

        string nombreArchivo = $"reserva_{id:N}.pdf";
        string rutaFinal = Path.Combine(_carpeta, nombreArchivo);

        if (File.Exists(rutaFinal))
        {
            return;
        }

        string? rutaImagenModelo = null;

        if (reserva.Reservado.Imagen != null)
        {
            try
            {
                rutaImagenModelo = await _servicioImagenModelo.ObtenerImagenAsync(reserva.Reservado, ct);
            }
            catch (InvalidOperationException e)
            {
                //  sin imagen si la ft ya no existe
                Consola.Error($"El comprobante de la reserva {reserva.Id} se genera sin foto: {e.Message}");
            }
        }

        byte[]? imagenModelo = null;

        if (rutaImagenModelo != null)
        {
            try
            {
                imagenModelo = await File.ReadAllBytesAsync(rutaImagenModelo, ct);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Consola.Error($"El comprobante de la reserva {reserva.Id} se genera sin foto: {e.Message}");
            }
        }

        string rutaTemporal = Path.Combine(_carpeta, $"{Path.GetFileNameWithoutExtension(nombreArchivo)}_{Guid.NewGuid():N}.tmp");

        try
        {
            GeneradorComprobantesPdf documento = new(reserva, imagenModelo);
            byte[] bytes = documento.GeneratePdf();
            await File.WriteAllBytesAsync(rutaTemporal, bytes, ct);
            File.Move(rutaTemporal, rutaFinal);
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
