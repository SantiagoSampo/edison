using Edison.Comun;
using Edison.Mensajeria;
using Edison.Repositorios;
using Edison.Repositorios.Interfaces;
using Edison.Servicios;
using Edison.ServidorDeEstadisticas.Config;
using Edison.ServidorDeEstadisticas.Consumidores;
using Edison.ServidorDeEstadisticas.EstadisticasEnVivo;
using Edison.ServidorDeEstadisticas.ServiciosGrpc;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;

namespace Edison.ServidorDeEstadisticas;

sealed class Program
{
    private static void AgregarRepositorios(IServiceCollection servicios)
    {
        servicios.AddDbContext<ContextoEstadisticas>(opciones => opciones.UseMySQL(
            Configuracion.Leer(ClavesConfig.CadenaConexionEstadisticas,
                "server=localhost;port=3307;user=edison;password=Edison.2026;database=edison_estadisticas;")));
        servicios.AddScoped<IRepositorioEstadisticas, RepositorioEstadisticas>();
    }

    private static void AgregarServicios(IServiceCollection servicios)
    {
        servicios.AddScoped<ServicioEstadisticas>();
    }

    private static void AgregarConsumoDeEventos(IServiceCollection servicios)
    {
        servicios.AddSingleton<DifusorEstadisticas>();
        servicios.AgregarConsumidorDeEventos<ConsumidorEstadisticas>();
    }

    static async Task Main(string[] args)
    {
        WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

        int puerto = Configuracion.LeerInt(ClavesConfig.PuertoEstadisticas, 8085);
        constructor.WebHost.ConfigureKestrel(opciones =>
            opciones.ListenAnyIP(puerto, escucha => escucha.Protocols = HttpProtocols.Http2));
        constructor.Logging.AddFilter("Microsoft", LogLevel.Warning);

        AgregarRepositorios(constructor.Services);
        AgregarServicios(constructor.Services);
        AgregarConsumoDeEventos(constructor.Services);
        constructor.Services.AddGrpc();

        await using WebApplication app = constructor.Build();

        using (IServiceScope scope = app.Services.CreateScope())
        {
            ContextoEstadisticas bd = scope.ServiceProvider.GetRequiredService<ContextoEstadisticas>();
            await bd.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
        }

        app.MapGrpcService<ServicioEstadisticasGrpc>();

        Consola.Info($"Servidor de estadísticas escuchando en el puerto {puerto}");
        await app.RunAsync();
    }
}
