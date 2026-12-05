namespace Edison.Eventos;

public static class ClavesDeRuteo
{
    public const string ModeloCreado = "modelo.creado";
    public const string ModeloModificado = "modelo.modificado";
    public const string ModeloEliminado = "modelo.eliminado";
    public const string ReservaConfirmada = "reserva.confirmada";
    public const string ReservaCancelada = "reserva.cancelada";
    public const string VentaRegistrada = "venta.registrada";

    public const string TodosLosModelos = "modelo.*";
    public const string TodasLasReservas = "reserva.*";
}
