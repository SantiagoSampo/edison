using System.Globalization;
using Edison.Contratos.Grpc;
using Edison.Dominio;
using Edison.Servicios;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace Edison.Servidor.ServiciosGrpc;

public class ServicioPrincipalGrpc(
    ServicioSesion servicioSesion,
    ServicioReservas servicioReservas,
    ServicioModelos servicioModelos) : Principal.PrincipalBase
{
    private readonly ServicioSesion _servicioSesion = servicioSesion;
    private readonly ServicioReservas _servicioReservas = servicioReservas;
    private readonly ServicioModelos _servicioModelos = servicioModelos;

    public override async Task<RespuestaAutenticar> Autenticar(SolicitudAutenticar solicitud, ServerCallContext contexto)
    {
        try
        {
            Usuario usuario = await _servicioSesion.AutenticarAsync(solicitud.Nombre, solicitud.Contra,
                contexto.CancellationToken);
            return new RespuestaAutenticar { Nombre = usuario.Nombre };
        }
        catch (ArgumentException)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Usuario o contraseña incorrectos."));
        }
    }

    public override async Task<RespuestaReservaParaPago> ObtenerReservaParaPago(
        SolicitudReserva solicitud,
        ServerCallContext contexto)
    {
        Reserva? reserva = await _servicioReservas.ObtenerReservaAsync(solicitud.IdReserva, contexto.CancellationToken);

        if (reserva == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "La reserva no existe."));
        }

        return new RespuestaReservaParaPago
        {
            IdReserva = reserva.Id,
            Estado = reserva.ReservaEstado.ToString(),
            Reservante = reserva.Reservante.Nombre,
            Importe = reserva.Importe.ToString(CultureInfo.InvariantCulture),
            Modelo = reserva.Reservado.Nombre
        };
    }

    public override async Task<RespuestaCatalogo> ObtenerCatalogo(
        SolicitudCatalogo solicitud,
        ServerCallContext contexto)
    {
        List<ModeloConDisponibilidad> catalogo =
            await _servicioModelos.ObtenerCatalogoAsync(contexto.CancellationToken);

        RespuestaCatalogo respuesta = new();
        respuesta.Modelos.AddRange(catalogo.Select(item => new ModeloCatalogo
        {
            Nombre = item.Modelo.Nombre,
            Descripcion = item.Modelo.Descripcion,
            Precio = item.Modelo.Precio,
            UnidadesDisponibles = item.UnidadesDisponibles,
            FechaEntrega = Timestamp.FromDateTime(item.Modelo.FechaEntrega.ToUniversalTime())
        }));

        return respuesta;
    }

    public override async Task<RespuestaReservasConfirmadas> ObtenerReservasConfirmadas(
        SolicitudReservasConfirmadas solicitud,
        ServerCallContext contexto)
    {
        List<Reserva> reservas;

        try
        {
            reservas = await _servicioReservas.ObtenerReservasConfirmadasDeUsuarioAsync(solicitud.Usuario,
                contexto.CancellationToken);
        }
        catch (KeyNotFoundException ex)
        {
            throw new RpcException(new Status(StatusCode.NotFound, ex.Message));
        }

        RespuestaReservasConfirmadas respuesta = new();
        respuesta.Reservas.AddRange(reservas.Select(reserva => new ReservaConfirmada
        {
            Id = reserva.Id,
            Modelo = reserva.Reservado?.Nombre ?? "Modelo eliminado",
            Cantidad = reserva.Cantidad,
            PrecioUnitario = reserva.PrecioUnitario.ToString(CultureInfo.InvariantCulture),
            Importe = reserva.Importe.ToString(CultureInfo.InvariantCulture),
            FechaCreacion = Timestamp.FromDateTime(DateTime.SpecifyKind(reserva.FechaYHoraCreacion, DateTimeKind.Utc))
        }));

        return respuesta;
    }
}
