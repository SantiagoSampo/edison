namespace Edison.Dominio;

public class Venta
{
    private Venta()
    {
    }

    public Venta(Reserva reserva, string idPago, DateTime fechaYHora)
    {
        if (string.IsNullOrWhiteSpace(idPago))
        {
            throw new ArgumentException("El identificador del pago no puede ser vacío.");
        }

        Reserva = reserva;
        IdPago = idPago;
        ModeloNombre = reserva.Reservado.Nombre;
        Importe = reserva.Importe;
        FechaYHora = fechaYHora;
    }

    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public Reserva Reserva { get; init; } = null!;
    public string IdPago { get; init; } = null!;
    public string ModeloNombre { get; init; } = null!;
    public decimal Importe { get; init; }
    public DateTime FechaYHora { get; init; }
}
