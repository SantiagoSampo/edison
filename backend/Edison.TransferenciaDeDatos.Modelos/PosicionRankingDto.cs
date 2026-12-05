namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record PosicionRankingDto(
    int Posicion,
    string Modelo,
    long UnidadesVendidas,
    int CantidadVentas,
    decimal TotalFacturado);
