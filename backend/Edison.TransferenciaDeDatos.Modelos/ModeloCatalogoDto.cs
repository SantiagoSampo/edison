namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record ModeloCatalogoDto(
    string Nombre,
    string Descripcion,
    double Precio,
    uint UnidadesDisponibles,
    DateTime FechaEntrega);
