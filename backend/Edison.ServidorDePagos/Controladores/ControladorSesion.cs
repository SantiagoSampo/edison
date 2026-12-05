using Edison.TransferenciaDeDatos.Modelos;
using Edison.Servicios;
using Edison.ServidorDePagos.Autenticacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Edison.ServidorDePagos.Controladores;

[ApiController]
[Route("api/sesiones")]
public class ControladorSesion(ServicioSesionPagos servicioSesion, ConfiguracionJwt jwt) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<RespuestaLoginDto>> IniciarSesion(SolicitudLoginDto solicitud, CancellationToken ct)
    {
        string nombre = await servicioSesion.AutenticarAsync(solicitud.Nombre, solicitud.Contra, ct);
        DateTime expira = DateTime.UtcNow.AddHours(2);

        return Ok(new RespuestaLoginDto(jwt.Emitir(nombre, expira), nombre, expira));
    }

}
