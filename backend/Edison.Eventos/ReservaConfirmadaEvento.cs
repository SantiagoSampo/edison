namespace Edison.Eventos;

public sealed record ReservaConfirmadaEvento(
    string IdReserva,
    string Usuario,
    string Modelo,
    uint Cantidad,
    decimal PrecioUnitario,
    decimal Importe,
    uint UnidadesDisponiblesModelo) : Evento;
