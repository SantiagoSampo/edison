namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record CambioCatalogoDto(
    string Tipo,
    string Nombre,
    string? Descripcion,
    double? Precio,
    uint? UnidadesDisponibles,
    DateTime? FechaEntrega);
