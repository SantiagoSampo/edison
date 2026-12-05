using Edison.Comun;
using Edison.ServidorDeComprobantes.Config;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QuestPDF.Infrastructure;
using Edison.ServidorDeComprobantes.Comprobantes;
using Edison.Mensajeria;
using Edison.ServidorDeComprobantes.Notificaciones;

namespace Edison.ServidorDeComprobantes;

sealed class Program
{
    static async Task Main(string[] args)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        HostApplicationBuilder constructor = Host.CreateApplicationBuilder(args);
        constructor.Logging.AddFilter("Microsoft", LogLevel.Warning);

        OpcionesComprobantes opciones = OpcionesComprobantes.DesdeConfiguracion();
        constructor.Services.AddSingleton(opciones);
        constructor.Services.AddSingleton<AlmacenComprobantes>();
        constructor.Services.AddSingleton(FabricaNotificadores.DesdeConfiguracion());
        constructor.Services.AgregarConsumidorDeEventos<ConsumidorComprobantes>();


        using IHost app = constructor.Build();

        Consola.Info($"Servidor de comprobantes iniciado en la instancia {Environment.MachineName}. " +
                     $"Carpeta: {opciones.Carpeta}");
        await app.RunAsync();
    }
}
