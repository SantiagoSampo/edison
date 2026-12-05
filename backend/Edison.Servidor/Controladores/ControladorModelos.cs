using System.Globalization;
using Edison.TransferenciaDeDatos.Modelos;
using Edison.TransferenciaDeDatos.Serializacion;
using Edison.Dominio;
using Edison.Protocolo.MensajeRespuesta;
using Edison.Protocolo.MensajeSolicitud;
using Edison.Servicios;
using Edison.Servidor.Auth;
using Edison.Servidor.Excepciones;

namespace Edison.Servidor.Controladores;

public sealed class ControladorModelos(
    AyudanteAuth ayudanteAuth,
    ServicioModelos servicioModelos)
{
    public async Task<Respuesta> ManejarAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        Usuario usuario = await ayudanteAuth.ObtenerUsuarioAutenticadoAsync(solicitud, ct);
        if (!solicitud.Encabezados.ContainsKey("Id"))
        {
            return solicitud.Accion switch
            {
                SolicitudAccion.Agregar => await AltaModeloAsync(usuario, solicitud, ct),
                SolicitudAccion.Obtener => await ObtenerModelosAsync(solicitud, ct),
                _ => throw new ExcepcionAccionNoPermitida()
            };
        }

        try
        {
            string id = solicitud["Id"];
            Modelo modelo = await servicioModelos.ConsultarModeloAsync(id, ct);
            return solicitud.Accion switch
            {
                SolicitudAccion.Obtener => await ObtenerModeloAsync(modelo, ct),
                SolicitudAccion.Modificar => await ModificarModeloAsync(usuario, modelo, solicitud, ct),
                SolicitudAccion.Eliminar => await EliminarModeloAsync(usuario, modelo, ct),
                _ => throw new ExcepcionAccionNoPermitida()
            };
        }
        catch (ArgumentException e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }

    private async Task<Respuesta> EliminarModeloAsync(Usuario usuario, Modelo modelo, CancellationToken ct)
    {
        try
        {
            await servicioModelos.EliminarModeloAsync(usuario, modelo.Nombre, ct);
            return new Respuesta(RespuestaEstado.Ok);
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }

    private async Task<Respuesta> ModificarModeloAsync(
        Usuario usuario,
        Modelo modelo,
        Solicitud solicitud,
        CancellationToken ct)
    {
        try
        {
            ModeloDto dto = SerializadorDto.DeserializarModelo(solicitud.CuerpoComoString);

            await servicioModelos.ModificarModeloAsync(
                usuario,
                modelo.Nombre,
                dto.Descripcion,
                dto.Precio,
                dto.FechaEntrega,
                dto.Stock,
                modelo.Imagen,
                ct);

            return new Respuesta(RespuestaEstado.Ok);
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }

    private async Task<Respuesta> ObtenerModeloAsync(Modelo modelo, CancellationToken ct)
    {
        ModeloDto modeloDto = await ModeloComoDtoAsync(modelo, ct);
        return new Respuesta(RespuestaEstado.Ok) { CuerpoComoString = SerializadorDto.Serializar(modeloDto) };
    }

    private async Task<Respuesta> ObtenerModelosAsync(Solicitud solicitud, CancellationToken ct)
    {
        solicitud.Encabezados.TryGetValue("Creador", out string? creador);
        solicitud.Encabezados.TryGetValue("Nombre", out string? nombre);
        solicitud.Encabezados.TryGetValue("Unidades-Disponibles-Minimo", out string? unidadesDisponiblesMinimoString);
        solicitud.Encabezados.TryGetValue("Precio-Maximo", out string? precioMaximoString);
        uint? unidadesDisponiblesMinimo =
            uint.TryParse(unidadesDisponiblesMinimoString, CultureInfo.InvariantCulture, out uint v1) ? v1 : null;
        double? precioMaximo = null;
        if (precioMaximoString is not null)
        {
            if (!double.TryParse(
                    precioMaximoString,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double valor)
                || !double.IsFinite(valor)
                || valor <= 0)
            {
                throw new ExcepcionSolicitudMala(
                    "El precio máximo debe ser un número finito mayor a cero.");
            }

            precioMaximo = valor;
        }

        List<Modelo> modelos = await servicioModelos.BuscarModelosAsync(creador: creador,
            nombre: nombre,
            unidadesDisponiblesMinimas: unidadesDisponiblesMinimo,
            precioMaximo: precioMaximo,
            ct: ct);

        List<ModeloDto> modelosDto = [];
        foreach (Modelo modelo in modelos)
        {
            modelosDto.Add(await ModeloComoDtoAsync(modelo, ct));
        }

        return new Respuesta(RespuestaEstado.Ok)
        {
            CuerpoComoString = SerializadorDto.SerializarLista(modelosDto, SerializadorDto.Serializar)
        };
    }

    private async Task<Respuesta> AltaModeloAsync(Usuario usuario, Solicitud solicitud, CancellationToken ct)
    {
        try
        {
            ModeloDto modeloDto = SerializadorDto.DeserializarModelo(solicitud.CuerpoComoString);
            try
            {
                await servicioModelos.AltaModeloAsync(usuario,
                    modeloDto.Nombre,
                    modeloDto.Descripcion,
                    modeloDto.Precio,
                    modeloDto.FechaEntrega,
                    modeloDto.Stock,
                    ct);
                return new Respuesta(RespuestaEstado.Creado);
            }
            catch (ArgumentException e)
            {
                throw new ExcepcionSolicitudMala(e.Message);
            }
        }
        catch (Exception e)
        {
            throw new ExcepcionSolicitudMala(e.Message);
        }
    }

    private async Task<ModeloDto> ModeloComoDtoAsync(Modelo modelo, CancellationToken ct)
    {
        ImagenDto? imagen = modelo.Imagen is not null ? new ImagenDto(modelo.Imagen.Id, modelo.Imagen.Extension) : null;
        return new ModeloDto(
            modelo.Nombre,
            modelo.Descripcion,
            modelo.Precio,
            modelo.FechaEntrega,
            modelo.Stock,
            await servicioModelos.ObtenerUnidadesDisponiblesAsync(modelo, ct),
            imagen
        );
    }
}
