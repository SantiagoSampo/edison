using System.Globalization;
using Edison.Comun;
using Edison.Contratos.Grpc;
using Grpc.Core;

namespace Edison.ClienteAdministrativo.Pantallas;

public sealed class PantallaEstadisticasGenerales(Estadisticas.EstadisticasClient cliente, IPantalla volver)
    : IPantalla
{
    public async Task<IPantalla?> MostrarAsync()
    {
        Consola.ImprimirEncabezado("ESTADÍSTICAS GENERALES");
        Consola.Info("Todos los filtros son opcionales: presione Enter para omitir cada uno.");

        SolicitudEstadisticasGenerales solicitud = PedirFiltros();

        try
        {
            EstadisticasGenerales generales = await cliente.ObtenerEstadisticasGeneralesAsync(solicitud);
            Mostrar(generales);
        }
        catch (RpcException e)
        {
            Consola.Error(Formato.Error(e));
        }

        Consola.Pausa("Presione cualquier tecla para volver al menú...");
        return volver;
    }

    private static SolicitudEstadisticasGenerales PedirFiltros()
    {
        SolicitudEstadisticasGenerales solicitud = new();

        DateTime? desde = Consola.PedirFecha("Desde (dd/mm/aaaa)");
        if (desde != null)
        {
            solicitud.Desde = AUtc(desde.Value);
        }

        DateTime? hasta = Consola.PedirFecha("Hasta, inclusive (dd/mm/aaaa)");
        if (hasta != null)
        {
            solicitud.Hasta = AUtc(hasta.Value.AddDays(1));
        }

        string modelo = Consola.PedirTexto("Modelo");
        if (!string.IsNullOrWhiteSpace(modelo))
        {
            solicitud.Modelo = modelo.Trim();
        }

        int? cantidadRanking = Consola.PedirEntero("Cantidad de posiciones del ranking");
        if (cantidadRanking != null)
        {
            solicitud.CantidadRanking = cantidadRanking.Value;
        }

        Consola.Info("Filtros aplicados: " +
                     $"desde {(desde?.ToString("dd/MM/yyyy") ?? "-")}, " +
                     $"hasta {(hasta?.ToString("dd/MM/yyyy") ?? "-")}, " +
                     $"modelo {(solicitud.HasModelo ? solicitud.Modelo : "-")}, " +
                     $"ranking {(cantidadRanking?.ToString() ?? "completo")}.");

        return solicitud;
    }

    private static string AUtc(DateTime fechaLocal)
    {
        return DateTime.SpecifyKind(fechaLocal.Date, DateTimeKind.Local)
            .ToUniversalTime()
            .ToString("O", CultureInfo.InvariantCulture);
    }

    private static void Mostrar(EstadisticasGenerales generales)
    {
        Consola.ImprimirTabla([
            ["TOTAL DE VENTAS", generales.TotalVentas.ToString()],
            ["UNIDADES VENDIDAS", generales.UnidadesVendidas.ToString()],
            ["FACTURACIÓN GENERAL", Formato.Importe(generales.FacturacionGeneral)]
        ]);

        if (generales.Ranking.Count == 0)
        {
            Consola.Info("No hay ventas para los filtros indicados.");
            return;
        }

        Consola.ImprimirSubencabezado("RANKING DE MODELOS MÁS VENDIDOS");
        Consola.ImprimirTabla([
            ["#", .. generales.Ranking.Select(p => p.Posicion.ToString())],
            ["MODELO", .. generales.Ranking.Select(p => p.Modelo)],
            ["UNIDADES", .. generales.Ranking.Select(p => p.UnidadesVendidas.ToString())],
            ["VENTAS", .. generales.Ranking.Select(p => p.CantidadVentas.ToString())],
            ["FACTURADO", .. generales.Ranking.Select(p => Formato.Importe(p.TotalFacturado))]
        ]);
    }
}
