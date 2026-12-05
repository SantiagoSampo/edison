using Edison.Dominio.Enums;

namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record PagoDto(
    string Id,
    string IdReserva,
    string Usuario,
    decimal Importe,
    PagoEstado Estado,
    DateTime FechaCreacion,
    DateTime? FechaProcesado,
    bool NotificadoAlPrincipal,
    string? ErrorNotificacion);
