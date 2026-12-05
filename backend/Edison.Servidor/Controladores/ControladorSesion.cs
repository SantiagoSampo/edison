using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;
using Edison.Servidor.Auth;
using Edison.Servidor.Excepciones;

namespace Edison.Servidor.Controladores;

public sealed class ControladorSesion(AyudanteAuth ayudanteAuth, ServicioAuditoria servicioAuditoria)
{
    public async Task<Respuesta> ManejarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        if (solicitud.Accion != SolicitudAccion.Agregar)
        {
            throw new ExcepcionAccionNoPermitida();
        }

        return await IniciarSesionAsync(solicitud, ct);
    }

    private async Task<Respuesta> IniciarSesionAsync(Solicitud solicitud, CancellationToken ct)
    {
        Usuario usuario = await ayudanteAuth.ObtenerUsuarioAutenticadoAsync(solicitud, ct);

        await servicioAuditoria.RegistrarAccionAsync(
            usuario,
            EntradaAuditoriaAccion.InicioSesion,
            "Usuario",
            usuario.Nombre,
            "Inicio sesión.",
            ct);

        return new Respuesta(RespuestaEstado.Ok);
    }
}
