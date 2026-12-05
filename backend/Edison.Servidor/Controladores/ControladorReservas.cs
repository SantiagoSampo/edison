using Edison.TransferenciaDeDatos.Modelos;
using Edison.TransferenciaDeDatos.Serializacion;
using Edison.Dominio;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;
using Edison.Servidor.Auth;
using Edison.Servidor.Excepciones;

namespace Edison.Servidor.Controladores;

public sealed class ControladorReservas(
    AyudanteAuth ayudanteAuth,
    ServicioReservas servicioReservas)
{
    public async Task<Respuesta> ManejarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        Usuario usuario = await ayudanteAuth.ObtenerUsuarioAutenticadoAsync(solicitud, ct);
        return solicitud.Accion switch
        {
            SolicitudAccion.Obtener => await ObtenerReservasAsync(usuario, ct),
            SolicitudAccion.Agregar => await AgregarReservaAsync(usuario, solicitud, ct),
            SolicitudAccion.Eliminar => await EliminarReservaAsync(usuario, solicitud, ct),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    private async Task<Respuesta> EliminarReservaAsync(Usuario usuario, Solicitud solicitud, CancellationToken ct)
    {
        try
        {
            string id = solicitud["Id"];
            await servicioReservas.CancelarReservaAsync(id, usuario, ct);
            return new Respuesta(RespuestaEstado.Ok);
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }

    private async Task<Respuesta> AgregarReservaAsync(Usuario usuario, Solicitud solicitud, CancellationToken ct)
    {
        try
        {
            ReservaDto reserva = SerializadorDto.DeserializarReserva(solicitud.CuerpoComoString);
            await servicioReservas.SolicitarReservaAsync(usuario, reserva.ModeloNombre, reserva.Cantidad, ct);
            return new Respuesta(RespuestaEstado.Creado);
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }

    private async Task<Respuesta> ObtenerReservasAsync(Usuario usuario, CancellationToken ct)
    {
        List<Reserva> reservas = await servicioReservas.ObtenerReservasDeUsuarioAsync(usuario, ct);
        List<ReservaDto> reservasDto =
        [
            .. reservas.Select(r => new ReservaDto(r.Id,
                r.Reservante.Nombre,
                r.Reservado?.Nombre ?? "Modelo eliminado",
                r.FechaYHoraCreacion,
                r.FechaYHoraUltimaActualizacion,
                r.Cantidad,
                r.PrecioUnitario,
                r.ReservaEstado))
        ];
        return new Respuesta(RespuestaEstado.Ok)
        {
            CuerpoComoString = SerializadorDto.SerializarLista(reservasDto, SerializadorDto.Serializar)
        };
    }
}
