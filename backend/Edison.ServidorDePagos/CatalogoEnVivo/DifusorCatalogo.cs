using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text.Json;
using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;

namespace Edison.ServidorDePagos.CatalogoEnVivo;

public sealed class DifusorCatalogo : IDisposable
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    private readonly ConcurrentDictionary<Guid, WebSocket> _conexiones = new();
    private readonly SemaphoreSlim _envio = new(1, 1);

    public int CantidadConectados => _conexiones.Count;

    public async Task AtenderAsync(WebSocket socket, CancellationToken ct)
    {
        Guid id = Guid.NewGuid();
        _conexiones[id] = socket;
        Consola.Info($"Navegador conectado al catálogo en vivo ({_conexiones.Count} conectados).");

        try
        {
            await EsperarCierreAsync(socket, ct);
        }
        catch (WebSocketException e)
        {
            Consola.Info($"Un navegador se desconectó sin cerrar la conexión: {e.Message}");
        }
        finally
        {
            _conexiones.TryRemove(id, out _);
            Consola.Info($"Navegador desconectado del catálogo en vivo ({_conexiones.Count} conectados).");
        }
    }

    public async Task DifundirAsync(CambioCatalogoDto cambio, CancellationToken ct)
    {
        ArraySegment<byte> mensaje = new(JsonSerializer.SerializeToUtf8Bytes(cambio, OpcionesJson));

        await _envio.WaitAsync(ct);
        try
        {
            foreach ((Guid id, WebSocket socket) in _conexiones)
            {
                await EnviarAsync(id, socket, mensaje, ct);
            }
        }
        finally
        {
            _envio.Release();
        }
    }

    private async Task EnviarAsync(Guid id, WebSocket socket, ArraySegment<byte> mensaje, CancellationToken ct)
    {
        if (socket.State != WebSocketState.Open)
        {
            _conexiones.TryRemove(id, out _);
            return;
        }

        try
        {
            await socket.SendAsync(mensaje, WebSocketMessageType.Text, endOfMessage: true, ct);
        }
        catch (WebSocketException e)
        {
            Consola.Error($"No se pudo enviar el cambio a un navegador: {e.Message}");
            _conexiones.TryRemove(id, out _);
        }
    }

    private static async Task EsperarCierreAsync(WebSocket socket, CancellationToken ct)
    {
        ArraySegment<byte> buffer = new(new byte[1024]);

        while (socket.State == WebSocketState.Open)
        {
            WebSocketReceiveResult resultado = await socket.ReceiveAsync(buffer, ct);

            if (resultado.MessageType == WebSocketMessageType.Close)
            {
                await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Conexión cerrada", ct);
            }
        }
    }

    public void Dispose()
    {
        _envio.Dispose();
    }
}
