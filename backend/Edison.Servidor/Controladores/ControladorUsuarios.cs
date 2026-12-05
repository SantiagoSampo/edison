using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;

namespace Edison.Servidor.Controladores;

public sealed class ControladorUsuarios(ServicioUsuarios servicioUsuarios)
{
    public async Task<Respuesta> ManejarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        if (solicitud.Accion != SolicitudAccion.Agregar)
        {
            return new Respuesta(RespuestaEstado.AccionNoPermitida);
        }

        return await CrearUsuarioAsync(solicitud, ct);
    }

    private async Task<Respuesta> CrearUsuarioAsync(Solicitud solicitud, CancellationToken ct)
    {
        try
        {
            string nombre = solicitud["Usuario"];
            string contra = solicitud["Contra"];
            try
            {
                await servicioUsuarios.RegistrarUsuarioAsync(nombre, contra, ct);
            }
            catch (ArgumentException e)
            {
                return new Respuesta(RespuestaEstado.ErrorDelCliente) { CuerpoComoString = e.Message };
            }

            return new Respuesta(RespuestaEstado.Ok);
        }
        catch (KeyNotFoundException)
        {
            return new Respuesta(RespuestaEstado.SolicitudMala);
        }
    }
}
