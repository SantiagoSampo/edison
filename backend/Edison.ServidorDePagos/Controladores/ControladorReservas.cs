using Edison.Servicios;
using Edison.TransferenciaDeDatos.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Edison.ServidorDePagos.Controladores;

[ApiController]
[Authorize]
[Route("api/reservas")]
public class ControladorReservas(ServicioPagos servicioPagos) : ControllerBase
{
    private string Usuario => User.Identity?.Name
                              ?? throw new UnauthorizedAccessException("El token no identifica al usuario.");

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaConfirmadaDto>>> ObtenerConfirmadas(CancellationToken ct)
    {
        List<ReservaConfirmadaDto> reservas = await servicioPagos.ObtenerReservasConfirmadasAsync(Usuario, ct);
        return Ok(reservas);
    }
}
