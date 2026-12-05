namespace Edison.ServidorDeComprobantes.Notificaciones;

public sealed record ComprobanteGenerado(
    string IdVenta,
    string Modelo,
    string Comprador,
    uint Cantidad,
    decimal Importe,
    DateTime FechaVentaUtc,
    string Archivo);
