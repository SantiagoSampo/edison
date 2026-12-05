namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record EstadisticasModeloDto(
    string Modelo,
    int ReservasConfirmadas,
    int VentasAcreditadas,
    long UnidadesVendidas,
    decimal TotalFacturado);
