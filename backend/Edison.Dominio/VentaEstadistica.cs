namespace Edison.Dominio;

public class VentaEstadistica
{
    private VentaEstadistica()
    {
    }

    public VentaEstadistica(string idVenta, string idReserva, string modelo, uint cantidad, decimal importe,
        DateTime fechaVenta)
    {
        if (string.IsNullOrWhiteSpace(idVenta))
        {
            throw new ArgumentException("El identificador de la venta no puede ser vacío.");
        }

        if (string.IsNullOrWhiteSpace(modelo))
        {
            throw new ArgumentException("El modelo de la venta no puede ser vacío.");
        }

        IdVenta = idVenta;
        IdReserva = idReserva;
        Modelo = modelo;
        Cantidad = cantidad;
        Importe = importe;
        FechaVenta = fechaVenta;
    }

    public string IdVenta { get; init; } = null!;
    public string IdReserva { get; init; } = null!;
    public string Modelo { get; init; } = null!;
    public uint Cantidad { get; init; }
    public decimal Importe { get; init; }
    public DateTime FechaVenta { get; init; }
}
