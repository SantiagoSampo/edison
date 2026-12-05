using Edison.Comun;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Edison.Servicios;
using Edison.ServidorDePagos.Config;

namespace Edison.ServidorDePagos.Procesamiento;

public class ProcesadorPagos(IServiceScopeFactory fabricaScope, ILogger<ProcesadorPagos> logger) : BackgroundService
{
    private const string Aleatorio = "aleatorio";
    private const string Acreditado = "acreditado";
    private const string Rechazado = "rechazado";

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        int segundos = Configuracion.LeerInt(ClavesConfig.SegundosProcesamientoPago, 5);
        string resultado = LeerResultado();
        using PeriodicTimer temporizador = new(TimeSpan.FromSeconds(segundos));

        while (await temporizador.WaitForNextTickAsync(ct))
        {
            try
            {
                using IServiceScope scope = fabricaScope.CreateScope();
                IRepositorioPagos repositorio = scope.ServiceProvider.GetRequiredService<IRepositorioPagos>();
                ServicioPagos servicioPagos = scope.ServiceProvider.GetRequiredService<ServicioPagos>();
                List<Pago> pendientes = await repositorio.ObtenerPendientesAsync(ct);

                foreach (Pago pago in pendientes)
                {
                    try
                    {
                        Pago procesado = await servicioPagos.ProcesarPendienteAsync(pago.Id, Acreditar(resultado), ct);
                        logger.LogInformation("Pago {IdPago} procesado: {Estado}.", procesado.Id, procesado.Estado);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        logger.LogError(ex, "Error procesando el pago {IdPago}.", pago.Id);
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error obteniendo los pagos pendientes.");
            }
        }
    }

    private string LeerResultado()
    {
        string resultado = Configuracion.Leer(ClavesConfig.ResultadoSimulacionPagos, Aleatorio).Trim().ToLowerInvariant();

        if (resultado is Aleatorio or Acreditado or Rechazado)
        {
            return resultado;
        }

        logger.LogWarning("Resultado de simulación de pagos '{Resultado}' inválido; se usa '{Aleatorio}'.",
            resultado, Aleatorio);
        return Aleatorio;
    }

    private static bool Acreditar(string resultado)
    {
        return resultado switch
        {
            Acreditado => true,
            Rechazado => false,
            _ => Random.Shared.Next(2) == 0
        };
    }
}
