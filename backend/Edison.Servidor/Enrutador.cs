using Edison.Comun;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servidor.Controladores;
using Edison.Servidor.Excepciones;

namespace Edison.Servidor;

public sealed class Enrutador(
    ControladorSesion controladorSesion,
    ControladorModelos controladorModelos,
    ControladorModelosImagen controladorModelosImagen,
    ControladorReservas controladorReservas,
    ControladorReservasComprobante controladorReservasComprobante,
    ControladorUsuarios controladorUsuarios,
    ControladorHistorial controladorHistorial)
{
    public async Task<Respuesta> ProcesarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        try
        {
            bool cargaImagen = solicitud.Recurso == "modelos/imagen" &&
                               solicitud.Accion == SolicitudAccion.Agregar;

            if (!cargaImagen)
            {
                await solicitud.LeerCuerpoAsync(ct);
            }

            return solicitud.Recurso switch
            {
                "sesion" => await controladorSesion.ManejarAsync(solicitud, ct),
                "modelos" => await controladorModelos.ManejarAsync(solicitud, ct),
                "modelos/imagen" => await controladorModelosImagen.ManejarAsync(solicitud, ct),
                "reservas" => await controladorReservas.ManejarAsync(solicitud, ct),
                "reservas/comprobante" => await controladorReservasComprobante.ManejarAsync(solicitud, ct),
                "usuarios" => await controladorUsuarios.ManejarAsync(solicitud, ct),
                "historial" => await controladorHistorial.ManejarAsync(solicitud, ct),
                _ => new Respuesta(RespuestaEstado.NoEncontrado)
            };
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception e)
        {
            RespuestaEstado estado = e switch
            {
                ExcepcionAccionNoPermitida => RespuestaEstado.AccionNoPermitida,
                ExcepcionNoAutorizado => RespuestaEstado.NoAutorizado,
                ExcepcionSolicitudMala => RespuestaEstado.SolicitudMala,
                _ => RespuestaEstado.ErrorDelServidor
            };
            if (estado == RespuestaEstado.ErrorDelServidor)
            {
                Consola.Error($"Error del servidor {e}");
            }

            return new Respuesta(estado) { CuerpoComoString = e.Message };
        }
    }
}
