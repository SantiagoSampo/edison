namespace Edison.Servicios.Interfaces;
using Edison.TransferenciaDeDatos.Modelos;

public interface IServidorPrincipal
{
    Task<string> AutenticarAsync(string nombre, string contra, CancellationToken ct);
    Task<ReservaParaPagoDto> ObtenerReservaParaPagoAsync(string idReserva, CancellationToken ct);
    Task<List<ModeloCatalogoDto>> ObtenerCatalogoAsync(CancellationToken ct);
    Task<List<ReservaConfirmadaDto>> ObtenerReservasConfirmadasAsync(string usuario, CancellationToken ct);
}
