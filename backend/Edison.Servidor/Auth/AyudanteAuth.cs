using Edison.Dominio;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;
using Edison.Servidor.Excepciones;

namespace Edison.Servidor.Auth;

public sealed class AyudanteAuth(ServicioSesion servicioSesion)
{
    public async Task<Usuario> ObtenerUsuarioAutenticadoAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        try
        {
            string nombre = solicitud["Usuario"];
            string contra = solicitud["Contra"];

            try
            {
                Usuario usuario = await servicioSesion.AutenticarAsync(nombre, contra, ct);
                return usuario;
            }
            catch (ArgumentException)
            {
                throw new ExcepcionNoAutorizado();
            }
        }
        catch (KeyNotFoundException)
        {
            throw new ExcepcionSolicitudMala("Faltan encabezados de autorización.");
        }
    }
}
