using Edison.Dominio.Enums;

namespace Edison.Dominio;

public class Reserva
{
    private Reserva()
    {
    }

    public Reserva(Usuario reservante,
        Modelo reservado,
        DateTime fechaYHoraCreacion,
        DateTime fechaYHoraUltimaActualizacion,
        uint cantidad,
        decimal precioUnitario,
        ReservaEstado reservaEstado)
    {
        Reservante = reservante;
        Reservado = reservado;
        FechaYHoraCreacion = fechaYHoraCreacion;
        FechaYHoraUltimaActualizacion = fechaYHoraUltimaActualizacion;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
        ReservaEstado = reservaEstado;
    }

    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public Usuario Reservante { get; init; } = null!;
    public Modelo Reservado { get; init; } = null!;
    public DateTime FechaYHoraCreacion { get; init; }
    public DateTime FechaYHoraUltimaActualizacion { get; set; }
    public uint Cantidad { get; init; }
    public decimal PrecioUnitario { get; init; }
    public ReservaEstado ReservaEstado { get; set; }
    public decimal Importe => PrecioUnitario * Cantidad;
}
