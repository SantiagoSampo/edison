using System.Text.Json;
using System.Threading.Channels;
using Edison.Eventos;

namespace Edison.Mensajeria;

public sealed record EventoPendiente(string RoutingKey, Guid IdEvento, byte[] Cuerpo);

public sealed class ColaEventos : IPublicadorEventos
{
    private readonly Channel<EventoPendiente> _pendientes =
        Channel.CreateUnbounded<EventoPendiente>(new UnboundedChannelOptions { SingleReader = true });

    public void Publicar(string routingKey, Evento evento)
    {
        byte[] cuerpo = JsonSerializer.SerializeToUtf8Bytes(evento, evento.GetType());
        _pendientes.Writer.TryWrite(new EventoPendiente(routingKey, evento.IdEvento, cuerpo));
    }

    public IAsyncEnumerable<EventoPendiente> LeerTodos(CancellationToken ct) =>
        _pendientes.Reader.ReadAllAsync(ct);
}
