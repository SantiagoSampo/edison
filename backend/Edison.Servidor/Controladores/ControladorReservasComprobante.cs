using Edison.Dominio;
using Edison.Protocolo.Datos;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;
using Edison.Servidor.Auth;
using Edison.Servidor.Excepciones;

namespace Edison.Servidor.Controladores;

public sealed class ControladorReservasComprobante(AyudanteAuth ayudanteAuth, ServicioReservas servicioReservas)
{
    public async Task<Respuesta> ManejarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        Usuario usuario = await ayudanteAuth.ObtenerUsuarioAutenticadoAsync(solicitud, ct);

        return solicitud.Accion switch
        {
            SolicitudAccion.Obtener => await ObtenerComprobanteAsync(usuario, solicitud, ct),
            _ => throw new ExcepcionAccionNoPermitida()
        };
    }

    private async Task<Respuesta> ObtenerComprobanteAsync(Usuario usuario, Solicitud solicitud, CancellationToken ct)
    {
        try
        {
            string id = solicitud["Id"];
            string ruta = await servicioReservas.ObtenerComprobanteAsync(id, usuario, ct);
            CuerpoArchivo cuerpo = await CuerpoArchivo.AbrirAsync(ruta, ct);
            return new Respuesta(RespuestaEstado.Ok) { Cuerpo = cuerpo };
        }
        catch (FileNotFoundException e)
        {
            return new Respuesta(RespuestaEstado.NoEncontrado) { CuerpoComoString = e.Message };
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }
}
