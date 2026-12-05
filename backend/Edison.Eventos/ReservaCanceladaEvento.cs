namespace Edison.Eventos;

public sealed record ReservaCanceladaEvento(
    string IdReserva,
    string Usuario,
    string Modelo,
    uint Cantidad,
    string EstadoAnterior,
    uint UnidadesDisponiblesModelo) : Evento;
