namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record ModeloDto(
    string Nombre,
    string Descripcion,
    double Precio,
    DateTime FechaEntrega,
    uint Stock,
    uint UnidadesDisponibles,
    ImagenDto? Imagen);
