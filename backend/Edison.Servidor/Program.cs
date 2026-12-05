using System.Net;
using Edison.Comun;
using Edison.Repositorios;
using Edison.Repositorios.Interfaces;
using Edison.Servicios;
using Edison.Servicios.Interfaces;
using Edison.Servidor.Auth;
using Edison.Servidor.Config;
using Edison.Servidor.Controladores;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Edison.Servidor.ServiciosGrpc;
using Edison.Servidor.Webhooks;
using Edison.Mensajeria;
using Edison.Servidor.Integraciones;
using Edison.Contratos.Grpc;

namespace Edison.Servidor;

sealed class Program
{
    private static void AgregarRepositorios(IServiceCollection servicios)
    {
        servicios.AddScoped<IRepositorioAuditoria, RepositorioAuditoria>();
        servicios.AddScoped<IRepositorioImagenesModelo, RepositorioImagenesModelo>(serviceProvider =>
        {
            string directorio = Path.GetFullPath(Configuracion.Leer(ClavesConfig.CarpetaFotos, "./imagenes-servidor"));
            return new RepositorioImagenesModelo(serviceProvider.GetRequiredService<DbContext>(), directorio);
        });
        servicios.AddScoped<IRepositorioModelos, RepositorioModelos>();
        servicios.AddScoped<IRepositorioReservas, RepositorioReservas>(serviceProvider =>
        {
            int segundosParaProcesarReserva = Configuracion.LeerInt(ClavesConfig.SegundosParaProcesarReserva, 5);
            return new RepositorioReservas(serviceProvider.GetRequiredService<DbContext>(), segundosParaProcesarReserva);
        });
        servicios.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        servicios.AddScoped<IRepositorioVentas, RepositorioVentas>();
    }

    private static void AgregarServicios(IServiceCollection servicios)
    {
        servicios.AddSingleton<ProgramadorReservas>();
        servicios.AddScoped<ServicioAuditoria>();
        servicios.AddScoped<ServicioImagenModelo>();
        servicios.AddScoped<ServicioModelos>();
        servicios.AddScoped<ServicioReservas>();
        servicios.AddScoped<ServicioSesion>();
        servicios.AddScoped<ServicioUsuarios>();
        servicios.AddScoped<IServicioComprobantes, ServicioComprobantesPdf>(serviceProvider =>
        {
            string directorio = Path.GetFullPath(Configuracion.Leer(ClavesConfig.CarpetaComprobantes, "./comprobantes-servidor"));
            return new ServicioComprobantesPdf(serviceProvider.GetRequiredService<ServicioImagenModelo>(), directorio);
        });
        servicios.AddScoped<ServicioVentas>();
        servicios.AgregarPublicacionDeEventos();
        servicios.AddGrpcClient<PagosInternos.PagosInternosClient>(opciones =>
            opciones.Address = new Uri(Configuracion.Leer(ClavesConfig.UrlGrpcPagos, "http://localhost:8086")));
        servicios.AddScoped<IServidorPagos, ServidorPagosGrpc>();
    }

    private static void AgregarControladores(IServiceCollection servicios)
    {
        servicios.AddScoped<AyudanteAuth>();
        servicios.AddScoped<ControladorHistorial>();
        servicios.AddScoped<ControladorModelos>();
        servicios.AddScoped<ControladorModelosImagen>();
        servicios.AddScoped<ControladorReservas>();
        servicios.AddScoped<ControladorReservasComprobante>();
        servicios.AddScoped<ControladorSesion>();
        servicios.AddScoped<ControladorUsuarios>();
    }

    private static void ConfigurarHttp(WebApplicationBuilder constructor)
    {
        int puertoGrpc = Configuracion.LeerInt(ClavesConfig.PuertoGrpc, 8083);
        int puertoWebhook = Configuracion.LeerInt(ClavesConfig.PuertoWebhook, 8084);

        constructor.WebHost.ConfigureKestrel(opciones =>
        {
            opciones.ListenAnyIP(puertoGrpc, escucha => escucha.Protocols = HttpProtocols.Http2);
            opciones.ListenAnyIP(puertoWebhook, escucha => escucha.Protocols = HttpProtocols.Http1);
        });

        constructor.Logging.AddFilter("Microsoft", LogLevel.Warning);
    }

    static async Task Main()
    {
        WebApplicationBuilder constructor = WebApplication.CreateBuilder();
        ConfigurarHttp(constructor);

        constructor.Services.AddDbContext<DbContext, ContextoBd>(
            options => options.UseMySQL(Configuracion.Leer(ClavesConfig.CadenaConexionBd,
                "server=localhost;user=edison;password=Edison.2026;database=edison;")));

        AgregarRepositorios(constructor.Services);
        AgregarServicios(constructor.Services);
        AgregarControladores(constructor.Services);

        constructor.Services.AddScoped<Enrutador>();
        constructor.Services.AddGrpc();

        await using WebApplication app = constructor.Build();
        app.MapGet("/salud", () => Results.Ok("Edison.Servidor"));
        app.MapGrpcService<ServicioPrincipalGrpc>();
        app.MapearWebhookPagos();

        IHostApplicationLifetime cicloVida = app.Lifetime;
        await app.StartAsync();

        using (IServiceScope scope = app.Services.CreateScope())
        {
            DbContext bd = scope.ServiceProvider.GetRequiredService<DbContext>();
            await bd.Database.MigrateAsync(cicloVida.ApplicationStopping);
        }

        await app.Services.GetRequiredService<ProgramadorReservas>().ReprogramarPendientesAsync(cicloVida.ApplicationStopping);

        IPAddress ip = Configuracion.LeerIp(ClavesConfig.IpServidor, "0.0.0.0");
        int puerto = Configuracion.LeerInt(ClavesConfig.PuertoServidor, 8082);
        int cantidadEnCola = Configuracion.LeerInt(ClavesConfig.ClientesEnColaMaximo, 10);

        IServiceScopeFactory fabricaScope = app.Services.GetRequiredService<IServiceScopeFactory>();

        ServidorEdison servidorEdison = new(ip, puerto, fabricaScope, cantidadEnCola);

        Task tareaServidor = servidorEdison.IniciarAsync(cicloVida.ApplicationStopping);

        Consola.Info($"Servidor escuchando en {ip}:{puerto}");
        if (!Console.IsInputRedirected)
        {
            _ = Task.Run(() =>
            {
                Consola.Pausa("Presione cualquier tecla para cerrar el servidor...\n");
                cicloVida.StopApplication();
            });
        }

        try
        {
            await tareaServidor;
        }
        finally
        {
            await app.StopAsync();
        }
    }
}
