using Edison.Comun;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Edison.Servicios.Interfaces;
using Edison.ServidorDePagos.Config;

namespace Edison.ServidorDePagos.Notificaciones;

public class ReintentadorNotificaciones(IServiceScopeFactory fabricaScope, ILogger<ReintentadorNotificaciones> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        int segundos = Configuracion.LeerInt(ClavesConfig.SegundosReintentoNotificacion, 10);
        using PeriodicTimer temporizador = new(TimeSpan.FromSeconds(segundos));

        while (await temporizador.WaitForNextTickAsync(ct))
        {
            try
            {
                using IServiceScope scope = fabricaScope.CreateScope();
                INotificadorPagos notificador = scope.ServiceProvider.GetRequiredService<INotificadorPagos>();

                if (!notificador.Activado)
                {
                    continue;
                }

                IRepositorioPagos repositorio = scope.ServiceProvider.GetRequiredService<IRepositorioPagos>();
                List<Pago> pendientes = await repositorio.ObtenerAcreditadosSinNotificarAsync(ct);

                foreach (Pago pago in pendientes)
                {
                    await notificador.NotificarAsync(pago, ct);
                    await repositorio.ActualizarAsync(pago, ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error reintentando notificaciones de pagos.");
            }
        }
    }
}
