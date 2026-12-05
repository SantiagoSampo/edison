using System.Threading.Channels;

namespace Edison.ServidorDeEstadisticas.EstadisticasEnVivo;

public sealed class SuscripcionModelo(string modelo)
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Modelo { get; } = modelo;


    public Channel<bool> Cambios { get; } = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });
}
