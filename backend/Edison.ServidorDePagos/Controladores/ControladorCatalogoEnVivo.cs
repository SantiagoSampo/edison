using System.Net.WebSockets;
using Edison.ServidorDePagos.CatalogoEnVivo;
using Microsoft.AspNetCore.Mvc;

namespace Edison.ServidorDePagos.Controladores;

[ApiController]
public class ControladorCatalogoEnVivo(DifusorCatalogo difusor) : ControllerBase
{
    [HttpGet("/ws/modelos")]
    public async Task Conectar()
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using WebSocket socket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        await difusor.AtenderAsync(socket, HttpContext.RequestAborted);
    }
}
