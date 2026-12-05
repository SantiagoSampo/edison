namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record ReservaParaPagoDto(string IdReserva, string Estado, string Reservante, decimal Importe, string Modelo);
