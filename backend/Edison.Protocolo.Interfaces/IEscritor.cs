namespace Edison.Protocolo.Interfaces;

public interface IEscritor
{
    Task EscribirByteAsync(byte valor, CancellationToken ct = default);
    Task EscribirInt32Async(int valor, CancellationToken ct = default);
    Task EscribirAsync(byte[] bytes, CancellationToken ct = default);
}
