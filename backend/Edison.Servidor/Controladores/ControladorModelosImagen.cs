using Edison.Dominio;
using Edison.Protocolo.Datos;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;
using Edison.Servidor.Auth;
using Edison.Servidor.Excepciones;

namespace Edison.Servidor.Controladores;

public sealed class ControladorModelosImagen(
    AyudanteAuth ayudanteAuth,
    ServicioModelos servicioModelos,
    ServicioImagenModelo servicioImagenModelo)
{
    public async Task<Respuesta> ManejarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        Usuario usuario = await ayudanteAuth.ObtenerUsuarioAutenticadoAsync(solicitud, ct);

        if (solicitud.Accion == SolicitudAccion.Agregar)
        {
            return await AgregarImagenAsync(usuario, solicitud, ct);
        }

        Modelo modelo;
        try
        {
            string id = solicitud["Id"];
            modelo = await servicioModelos.ConsultarModeloAsync(id, ct);
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }

        return solicitud.Accion switch
        {
            SolicitudAccion.Obtener => await ObtenerImagenAsync(modelo, ct),
            SolicitudAccion.Eliminar => await EliminarImagenAsync(usuario, modelo, ct),
            _ => throw new ExcepcionAccionNoPermitida()
        };
    }

    private async Task<Respuesta> EliminarImagenAsync(Usuario usuario, Modelo modelo, CancellationToken ct)
    {
        try
        {
            await servicioImagenModelo.EliminarImagenAsync(usuario, modelo, ct);
            return new Respuesta(RespuestaEstado.Ok);
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }

    private async Task<Respuesta> AgregarImagenAsync(Usuario usuario, Solicitud solicitud, CancellationToken ct)
    {
        string extension;
        try
        {
            extension = solicitud["Extension"];
        }
        catch (KeyNotFoundException)
        {
            throw new ExcepcionSolicitudMala(
                "Se requiere saber la extension de la imagen para agregarla al modelo.");
        }

        string rutaTemporal = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.tmp");

        try
        {
            solicitud.Cuerpo = await CuerpoArchivo.CrearVacioAsync(rutaTemporal, ct);
            await solicitud.LeerCuerpoAsync(ct);
            ct.ThrowIfCancellationRequested();

            await servicioImagenModelo.ConfigurarImagenAsync(usuario, solicitud["Id"], extension, rutaTemporal, ct);
            return new Respuesta(RespuestaEstado.Creado);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
        finally
        {
            if (File.Exists(rutaTemporal))
            {
                File.Delete(rutaTemporal);
            }
        }
    }

    private async Task<Respuesta> ObtenerImagenAsync(Modelo modelo, CancellationToken ct)
    {
        try
        {
            string ruta = await servicioImagenModelo.ObtenerImagenAsync(modelo, ct);
            CuerpoArchivo cuerpo = await CuerpoArchivo.AbrirAsync(ruta, ct);
            return new Respuesta(RespuestaEstado.Ok) { Cuerpo = cuerpo };
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }
}
