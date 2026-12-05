namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record EstadisticasGeneralesDto(
    int TotalVentas,
    long UnidadesVendidas,
    decimal FacturacionGeneral,
    IReadOnlyList<PosicionRankingDto> Ranking);
