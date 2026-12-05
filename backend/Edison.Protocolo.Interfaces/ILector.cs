namespace Edison.Protocolo.Interfaces;

public interface ILector
{
    Task<byte> LeerByteAsync(CancellationToken ct = default);
    Task<int> LeerInt32Async(CancellationToken ct = default);
    Task LeerAsync(byte[] salida, CancellationToken ct = default);
    Task DescartarAsync(int bytes, CancellationToken ct = default);
}
