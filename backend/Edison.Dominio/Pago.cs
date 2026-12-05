using Edison.Dominio.Enums;

namespace Edison.Dominio;

public class Pago
{
    private Pago()
    {
    }

    public Pago(string idReserva, string usuario, decimal importe, DateTime fechaCreacion)
    {
        if (string.IsNullOrWhiteSpace(idReserva))
        {
            throw new ArgumentException("El identificador de la reserva no puede ser vacío.");
        }

        IdReserva = idReserva;
        Usuario = usuario;
        Importe = importe;
        FechaCreacion = fechaCreacion;
        Estado = PagoEstado.Pendiente;
    }

    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string IdReserva { get; init; } = null!;
    public string Usuario { get; init; } = null!;
    public decimal Importe { get; init; }
    public PagoEstado Estado { get; set; }
    public DateTime FechaCreacion { get; init; }
    public DateTime? FechaProcesado { get; set; }
    public bool NotificadoAlPrincipal { get; set; }
    public string? ErrorNotificacion { get; set; }
}
