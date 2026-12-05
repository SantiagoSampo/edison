using Edison.TransferenciaDeDatos.Modelos;
using Edison.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Edison.ServidorDePagos.Controladores;

[ApiController]
[Route("api/modelos")]
public class ControladorCatalogo(IServidorPrincipal servidorPrincipal) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ModeloCatalogoDto>>> Obtener(CancellationToken ct)
    {
        List<ModeloCatalogoDto> catalogo = await servidorPrincipal.ObtenerCatalogoAsync(ct);
        return Ok(catalogo);
    }
}
