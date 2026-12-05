namespace Edison.Eventos;

public sealed record VentaRegistradaEvento(
    string IdVenta,
    string IdReserva,
    string IdPago,
    string Comprador,
    string Modelo,
    string DescripcionModelo,
    uint Cantidad,
    decimal PrecioUnitario,
    decimal Importe,
    DateTime FechaVentaUtc) : Evento;
