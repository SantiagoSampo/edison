using System.Net;
using System.Net.Sockets;
using Edison.Comun;
using Microsoft.Extensions.DependencyInjection;

namespace Edison.Servidor;

public class ServidorEdison
{
    private readonly Socket _socket;
    private readonly IServiceScopeFactory _fabricaScope;
    private readonly int _cantidadEnCola;
    private bool _corriendo;

    private readonly List<ManejadorCliente> _clientesActivos = [];
    private readonly object _candadoClientesActivos = new();

    public ServidorEdison(IPAddress ip, int puerto, IServiceScopeFactory fabricaScope, int cantidadEnCola = 10)
    {
        _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        EndPoint endPoint = new IPEndPoint(ip, puerto);
        _fabricaScope = fabricaScope;
        _cantidadEnCola = cantidadEnCola;
        _socket.Bind(endPoint);
    }

    public async Task IniciarAsync(CancellationToken ct)
    {
        if (_corriendo)
        {
            throw new InvalidOperationException("Servidor ya inicializado.");
        }

        _socket.Listen(_cantidadEnCola);
        _corriendo = true;

        try
        {
            await AceptarClientesAsync(ct);
        }
        finally
        {
            Finalizar();
        }
    }

    private async Task AceptarClientesAsync(CancellationToken ct)
    {
        try
        {
            while (_corriendo && !ct.IsCancellationRequested)
            {
                Socket socketCliente =
                    await _socket.AcceptAsync(ct);

                ManejadorCliente manejadorCliente =
                    new(socketCliente, this);

                lock (_candadoClientesActivos)
                {
                    _clientesActivos.Add(manejadorCliente);
                }

                _ = manejadorCliente.IniciarAsync(ct);
            }
        }
        catch (OperationCanceledException)
            when (ct.IsCancellationRequested)
        {
        }
        catch (SocketException e)
        {
            if (_corriendo)
            {
                Consola.Error(e.ToString());
            }
        }
    }

    public void EliminarCliente(ManejadorCliente cliente)
    {
        lock (_candadoClientesActivos)
        {
            _clientesActivos.Remove(cliente);
        }
    }

    public void Finalizar()
    {
        _corriendo = false;

        List<ManejadorCliente> clientes;
        lock (_candadoClientesActivos)
        {
            clientes = [.. _clientesActivos];
            _clientesActivos.Clear();
        }

        foreach (ManejadorCliente cliente in clientes)
        {
            cliente.Finalizar();
        }

        _socket.Close();
    }

    public IServiceScope CrearScope()
    {
        return _fabricaScope.CreateScope();
    }
}
