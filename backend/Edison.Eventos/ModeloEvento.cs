namespace Edison.Eventos;

public sealed record ModeloEvento(
    string Nombre,
    string Descripcion,
    double Precio,
    uint Stock,
    uint UnidadesDisponibles,
    DateTime FechaEntrega) : Evento;
