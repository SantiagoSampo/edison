using System.Globalization;
using Edison.Contratos.Grpc;
using Edison.Servicios.Excepciones;
using Edison.Servicios.Interfaces;
using Edison.TransferenciaDeDatos.Modelos;
using Grpc.Core;

namespace Edison.ServidorDePagos.Integraciones;

public class ServidorPrincipalGrpc(Principal.PrincipalClient cliente) : IServidorPrincipal
{
    private const string MensajeNoDisponible = "El servidor principal no está disponible.";

    private readonly Principal.PrincipalClient _cliente = cliente;

    public async Task<string> AutenticarAsync(string nombre, string contra, CancellationToken ct)
    {
        try
        {
            RespuestaAutenticar respuesta = await _cliente.AutenticarAsync(
                new SolicitudAutenticar { Nombre = nombre, Contra = contra }, cancellationToken: ct);

            return respuesta.Nombre;
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.Unauthenticated)
        {
            throw new ExcepcionCredencialesInvalidas(ex.Status.Detail);
        }
        catch (RpcException ex) when (EsNoDisponible(ex))
        {
            throw new ExcepcionPrincipalNoDisponible(MensajeNoDisponible);
        }
    }

    public async Task<ReservaParaPagoDto> ObtenerReservaParaPagoAsync(string idReserva, CancellationToken ct)
    {
        try
        {
            RespuestaReservaParaPago respuesta = await _cliente.ObtenerReservaParaPagoAsync(
                new SolicitudReserva { IdReserva = idReserva },
                deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: ct);

            return new ReservaParaPagoDto(
                respuesta.IdReserva,
                respuesta.Estado,
                respuesta.Reservante,
                decimal.Parse(respuesta.Importe, CultureInfo.InvariantCulture),
                respuesta.Modelo);
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
        {
            throw new KeyNotFoundException(ex.Status.Detail);
        }
        catch (RpcException ex) when (EsNoDisponible(ex))
        {
            throw new ExcepcionPrincipalNoDisponible(MensajeNoDisponible);
        }
    }

    public async Task<List<ModeloCatalogoDto>> ObtenerCatalogoAsync(CancellationToken ct)
    {
        try
        {
            RespuestaCatalogo respuesta = await _cliente.ObtenerCatalogoAsync(new SolicitudCatalogo(),
                cancellationToken: ct);

            return respuesta.Modelos
                .Select(modelo => new ModeloCatalogoDto(
                    modelo.Nombre,
                    modelo.Descripcion,
                    modelo.Precio,
                    modelo.UnidadesDisponibles,
                    modelo.FechaEntrega.ToDateTime()))
                .ToList();
        }
        catch (RpcException ex) when (EsNoDisponible(ex))
        {
            throw new ExcepcionPrincipalNoDisponible(MensajeNoDisponible);
        }
    }

    public async Task<List<ReservaConfirmadaDto>> ObtenerReservasConfirmadasAsync(string usuario, CancellationToken ct)
    {
        try
        {
            RespuestaReservasConfirmadas respuesta = await _cliente.ObtenerReservasConfirmadasAsync(
                new SolicitudReservasConfirmadas { Usuario = usuario }, cancellationToken: ct);

            return respuesta.Reservas
                .Select(reserva => new ReservaConfirmadaDto(
                    reserva.Id,
                    reserva.Modelo,
                    reserva.Cantidad,
                    decimal.Parse(reserva.PrecioUnitario, CultureInfo.InvariantCulture),
                    decimal.Parse(reserva.Importe, CultureInfo.InvariantCulture),
                    reserva.FechaCreacion.ToDateTime()))
                .ToList();
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
        {
            throw new KeyNotFoundException(ex.Status.Detail);
        }
        catch (RpcException ex) when (EsNoDisponible(ex))
        {
            throw new ExcepcionPrincipalNoDisponible(MensajeNoDisponible);
        }
    }

    private static bool EsNoDisponible(RpcException ex)
    {
        return ex.StatusCode is StatusCode.Unavailable or StatusCode.DeadlineExceeded;
    }
}
