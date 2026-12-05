namespace Edison.Dominio;

public class ReservaEstadistica
{
    private ReservaEstadistica()
    {
    }

    public ReservaEstadistica(string idReserva, string modelo, uint cantidad, decimal importe, DateTime fechaConfirmacion)
    {
        if (string.IsNullOrWhiteSpace(idReserva))
        {
            throw new ArgumentException("El identificador de la reserva no puede ser vacío.");
        }

        if (string.IsNullOrWhiteSpace(modelo))
        {
            throw new ArgumentException("El modelo de la reserva no puede ser vacío.");
        }

        IdReserva = idReserva;
        Modelo = modelo;
        Cantidad = cantidad;
        Importe = importe;
        FechaConfirmacion = fechaConfirmacion;
    }

    public string IdReserva { get; init; } = null!;
    public string Modelo { get; init; } = null!;
    public uint Cantidad { get; init; }
    public decimal Importe { get; init; }
    public DateTime FechaConfirmacion { get; init; }
    public bool Cancelada { get; set; }
}
