using Edison.Servicios.Interfaces;

namespace Edison.Servicios;

public class ServicioSesionPagos(IServidorPrincipal servidorPrincipal)
{
    private readonly IServidorPrincipal _servidorPrincipal = servidorPrincipal;

    public Task<string> AutenticarAsync(string nombre, string contra, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(contra))
        {
            throw new ArgumentException("Debe indicar usuario y contraseña.");
        }

        return _servidorPrincipal.AutenticarAsync(nombre, contra, ct);
    }
}
