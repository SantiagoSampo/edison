namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record FiltroEstadisticasDto(
    DateTime? Desde,
    DateTime? Hasta,
    string? Modelo,
    int? CantidadRanking);
