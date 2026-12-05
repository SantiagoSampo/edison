using System.Net.Sockets;
using Edison.Protocolo.Interfaces;

namespace Edison.Comun;

public class ProtocoloHelper : ILector, IEscritor
{
    private readonly Socket _socket;

    public ProtocoloHelper(Socket socket)
    {
        _socket = socket;
    }

    public async Task<byte> LeerByteAsync(CancellationToken ct = default)
    {
        byte[] bytes = await RecibirAsync(_socket, 1, ct);
        return bytes[0];
    }

    public async Task<int> LeerInt32Async(CancellationToken ct = default)
    {
        byte[] bytes = await RecibirAsync(_socket, sizeof(int), ct);
        return BitConverter.ToInt32(bytes);
    }

    public async Task LeerAsync(byte[] salida, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(salida);

        byte[] recibidos = await RecibirAsync(_socket, salida.Length, ct);
        Array.Copy(recibidos, salida, salida.Length);
    }

    public async Task DescartarAsync(int bytes, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bytes);

        byte[] buffer = new byte[Math.Min(bytes, 8192)];

        while (bytes > 0)
        {
            int bytesLeidos = await _socket.ReceiveAsync(
                buffer.AsMemory(0, Math.Min(bytes, buffer.Length)),
                SocketFlags.None,
                ct);

            if (bytesLeidos == 0)
            {
                throw new EndOfStreamException(
                    "The socket closed before all bytes were discarded.");
            }

            bytes -= bytesLeidos;
        }
    }

    public async Task EscribirByteAsync(byte bte, CancellationToken ct = default)
    {
        await EnviarAsync(_socket, [bte], ct);
    }

    public async Task EscribirInt32Async(int int32, CancellationToken ct = default)
    {
        await EnviarAsync(_socket, BitConverter.GetBytes(int32), ct);
    }

    public async Task EscribirAsync(byte[] bytes, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        await EnviarAsync(_socket, bytes, ct);
    }

    public static async Task<byte[]> RecibirAsync(
        Socket socket,
        int largo,
        CancellationToken ct = default)
    {
        byte[] buffer = new byte[largo];
        int size = buffer.Length;
        int offset = 0;

        while (offset < size)
        {
            int bytesRecibidos = await socket.ReceiveAsync(
                buffer.AsMemory(offset, size - offset),
                SocketFlags.None,
                ct);

            if (bytesRecibidos == 0)
            {
                throw new SocketException((int)SocketError.ConnectionReset);
            }

            offset += bytesRecibidos;
        }

        return buffer;
    }

    public static async Task EnviarAsync(
        Socket socket,
        byte[] data,
        CancellationToken ct = default)
    {
        int size = data.Length;
        int offset = 0;

        while (offset < size)
        {
            int bytesEnviados = await socket.SendAsync(
                data.AsMemory(offset, size - offset),
                SocketFlags.None,
                ct);

            if (bytesEnviados == 0)
            {
                throw new SocketException((int)SocketError.ConnectionReset);
            }

            offset += bytesEnviados;
        }
    }
}
