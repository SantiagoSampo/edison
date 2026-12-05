using System.Globalization;
using Edison.Contratos.Grpc;
using Edison.Servicios;
using Edison.ServidorDeEstadisticas.EstadisticasEnVivo;
using Edison.TransferenciaDeDatos.Modelos;
using Grpc.Core;

namespace Edison.ServidorDeEstadisticas.ServiciosGrpc;

public class ServicioEstadisticasGrpc(
    ServicioEstadisticas servicioEstadisticas,
    DifusorEstadisticas difusor,
    IServiceScopeFactory fabricaScopes) : Estadisticas.EstadisticasBase
{
    private readonly ServicioEstadisticas _servicioEstadisticas = servicioEstadisticas;
    private readonly DifusorEstadisticas _difusor = difusor;
    private readonly IServiceScopeFactory _fabricaScopes = fabricaScopes;

    public override async Task<RespuestaModelos> ObtenerModelos(SolicitudModelos solicitud, ServerCallContext contexto)
    {
        List<string> modelos = await _servicioEstadisticas.ObtenerModelosAsync(contexto.CancellationToken);

        RespuestaModelos respuesta = new();
        respuesta.Modelos.AddRange(modelos);
        return respuesta;
    }

    public override async Task<EstadisticasModelo> ObtenerEstadisticasModelo(
        SolicitudEstadisticasModelo solicitud,
        ServerCallContext contexto)
    {
        EstadisticasModeloDto estadisticas =
            await ObtenerDeModeloAsync(_servicioEstadisticas, solicitud.Modelo, contexto.CancellationToken);
        return AGrpc(estadisticas);
    }

    public override async Task SeguirEstadisticasModelo(
        SolicitudEstadisticasModelo solicitud,
        IServerStreamWriter<EstadisticasModelo> respuesta,
        ServerCallContext contexto)
    {
        CancellationToken ct = contexto.CancellationToken;

        SuscripcionModelo suscripcion = _difusor.Suscribir(solicitud.Modelo);
        try
        {
            await respuesta.WriteAsync(
                AGrpc(await ObtenerDeModeloAsync(_servicioEstadisticas, solicitud.Modelo, ct)), ct);

            await foreach (bool _ in suscripcion.Cambios.Reader.ReadAllAsync(ct))
            {
                await using AsyncServiceScope scope = _fabricaScopes.CreateAsyncScope();
                ServicioEstadisticas servicio = scope.ServiceProvider.GetRequiredService<ServicioEstadisticas>();

                await respuesta.WriteAsync(AGrpc(await ObtenerDeModeloAsync(servicio, solicitud.Modelo, ct)), ct);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
        finally
        {
            _difusor.Desuscribir(suscripcion);
        }
    }

    public override async Task<EstadisticasGenerales> ObtenerEstadisticasGenerales(
        SolicitudEstadisticasGenerales solicitud,
        ServerCallContext contexto)
    {
        FiltroEstadisticasDto filtro = new(
            solicitud.HasDesde ? LeerFecha(solicitud.Desde, "desde") : null,
            solicitud.HasHasta ? LeerFecha(solicitud.Hasta, "hasta") : null,
            solicitud.HasModelo ? solicitud.Modelo : null,
            solicitud.HasCantidadRanking ? solicitud.CantidadRanking : null);

        EstadisticasGeneralesDto generales;
        try
        {
            generales = await _servicioEstadisticas.ObtenerGeneralesAsync(filtro, contexto.CancellationToken);
        }
        catch (ArgumentException e)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, e.Message));
        }

        EstadisticasGenerales respuesta = new()
        {
            TotalVentas = generales.TotalVentas,
            UnidadesVendidas = generales.UnidadesVendidas,
            FacturacionGeneral = AImporte(generales.FacturacionGeneral)
        };
        respuesta.Ranking.AddRange(generales.Ranking.Select(posicion => new PosicionRanking
        {
            Posicion = posicion.Posicion,
            Modelo = posicion.Modelo,
            UnidadesVendidas = posicion.UnidadesVendidas,
            CantidadVentas = posicion.CantidadVentas,
            TotalFacturado = AImporte(posicion.TotalFacturado)
        }));

        return respuesta;
    }

    private static async Task<EstadisticasModeloDto> ObtenerDeModeloAsync(ServicioEstadisticas servicio,
        string modelo, CancellationToken ct)
    {
        try
        {
            return await servicio.ObtenerDeModeloAsync(modelo, ct);
        }
        catch (KeyNotFoundException e)
        {
            throw new RpcException(new Status(StatusCode.NotFound, e.Message));
        }
    }

    private static EstadisticasModelo AGrpc(EstadisticasModeloDto estadisticas)
    {
        return new EstadisticasModelo
        {
            Modelo = estadisticas.Modelo,
            ReservasConfirmadas = estadisticas.ReservasConfirmadas,
            VentasAcreditadas = estadisticas.VentasAcreditadas,
            UnidadesVendidas = estadisticas.UnidadesVendidas,
            TotalFacturado = AImporte(estadisticas.TotalFacturado)
        };
    }

    private static string AImporte(decimal importe)
    {
        return importe.ToString(CultureInfo.InvariantCulture);
    }

    private static DateTime LeerFecha(string texto, string campo)
    {
        if (DateTime.TryParse(texto, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime fecha))
        {
            return fecha;
        }

        throw new RpcException(new Status(StatusCode.InvalidArgument,
            $"La fecha '{campo}' debe estar en formato ISO 8601 (por ejemplo 2026-11-20)."));
    }
}
