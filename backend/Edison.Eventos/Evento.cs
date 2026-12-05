namespace Edison.Eventos;

public abstract record Evento
{
    public Guid IdEvento { get; init; } = Guid.NewGuid();
    public DateTime OcurridoUtc { get; init; } = DateTime.UtcNow;
}
