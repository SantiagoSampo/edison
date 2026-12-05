namespace Edison.Servicios.Interfaces;

public interface IServidorPagos
{
    Task<bool> TienePagoVigenteAsync(string idReserva, CancellationToken ct);
}
