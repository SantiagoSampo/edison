using Edison.TransferenciaDeDatos.Modelos;
using Edison.Dominio;
using Edison.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Edison.ServidorDePagos.Controladores;

[ApiController]
[Authorize]
[Route("api")]
public class ControladorPagos(ServicioPagos servicioPagos) : ControllerBase
{
    private string Usuario => User.Identity?.Name
                              ?? throw new UnauthorizedAccessException("El token no identifica al usuario.");

    [HttpPost("pagos")]
    public async Task<ActionResult<PagoDto>> Registrar(SolicitudPagoDto solicitud, CancellationToken ct)
    {
        Pago pago = await servicioPagos.RegistrarAsync(solicitud.IdReserva, Usuario, ct);
        return CreatedAtAction(nameof(Obtener), new { idPago = pago.Id }, ADto(pago));
    }

    [HttpGet("pagos")]
    public async Task<ActionResult<IEnumerable<PagoDto>>> ObtenerMisPagos(CancellationToken ct)
    {
        List<Pago> pagos = await servicioPagos.ObtenerDelUsuarioAsync(Usuario, ct);
        return Ok(pagos.Select(ADto));
    }

    [HttpGet("pagos/{idPago}")]
    public async Task<ActionResult<PagoDto>> Obtener(string idPago, CancellationToken ct)
    {
        Pago pago = await servicioPagos.ObtenerAsync(idPago, Usuario, ct);
        return Ok(ADto(pago));
    }

    [HttpGet("reservas/{idReserva}/pagos")]
    public async Task<ActionResult<IEnumerable<PagoDto>>> ObtenerPorReserva(string idReserva, CancellationToken ct)
    {
        List<Pago> pagos = await servicioPagos.ObtenerPorReservaAsync(idReserva, Usuario, ct);
        return Ok(pagos.Select(ADto));
    }

    private static PagoDto ADto(Pago pago)
    {
        return new PagoDto(pago.Id, pago.IdReserva, pago.Usuario, pago.Importe, pago.Estado,
            pago.FechaCreacion, pago.FechaProcesado, pago.NotificadoAlPrincipal, pago.ErrorNotificacion);
    }
}
