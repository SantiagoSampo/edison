using Edison.Dominio.Enums;

namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record ReservaDto(
    string Id,
    string ReservanteNombre,
    string ModeloNombre,
    DateTime FechaYHoraCreacion,
    DateTime FechaYHoraUltimaActualizacion,
    uint Cantidad,
    decimal PrecioUnitario,
    ReservaEstado ReservaEstado);
