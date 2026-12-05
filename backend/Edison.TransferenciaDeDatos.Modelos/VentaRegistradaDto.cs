namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record VentaRegistradaDto(string IdVenta, string IdReserva, string IdPago, decimal Importe, DateTime FechaYHora);
