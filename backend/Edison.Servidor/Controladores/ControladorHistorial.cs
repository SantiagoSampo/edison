using Edison.TransferenciaDeDatos.Modelos;
using Edison.TransferenciaDeDatos.Serializacion;
using Edison.Dominio;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;
using Edison.Servidor.Auth;

namespace Edison.Servidor.Controladores;

public sealed class ControladorHistorial(AyudanteAuth ayudanteAuth, ServicioAuditoria servicioAuditoria)
{
    public async Task<Respuesta> ManejarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        Usuario usuario = await ayudanteAuth.ObtenerUsuarioAutenticadoAsync(solicitud, ct);

        return await ObtenerHistorialAsync(usuario, ct);
    }

    private async Task<Respuesta> ObtenerHistorialAsync(Usuario usuario, CancellationToken ct)
    {
        List<EntradaAuditoria> entradas = await servicioAuditoria.ObtenerEntradasDeUsuarioAsync(usuario, ct);
        List<EntradaAuditoriaDto> entradasDto = [.. entradas.Select(e => new EntradaAuditoriaDto(e.Actor.Nombre,
            e.FechaYHora,
            e.Accion,
            e.EntidadAfectada,
            e.Concepto,
            e.Detalles))];
        return new Respuesta(RespuestaEstado.Ok)
        {
            CuerpoComoString = SerializadorDto.SerializarLista(entradasDto, SerializadorDto.Serializar)
        };
    }
}
