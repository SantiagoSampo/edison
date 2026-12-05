namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record ReservaConfirmadaDto(
    string Id,
    string Modelo,
    uint Cantidad,
    decimal PrecioUnitario,
    decimal Importe,
    DateTime FechaCreacion);
