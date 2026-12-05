using System.Text.Json.Serialization;
using Edison.Comun;
using Edison.Contratos.Grpc;
using Edison.Mensajeria;
using Edison.Repositorios;
using Edison.Repositorios.Interfaces;
using Edison.Servicios;
using Edison.Servicios.Interfaces;
using Edison.ServidorDePagos.Autenticacion;
using Edison.ServidorDePagos.CatalogoEnVivo;
using Edison.ServidorDePagos.Config;
using Edison.ServidorDePagos.Integraciones;
using Edison.ServidorDePagos.ManejoErrores;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Edison.ServidorDePagos.Notificaciones;
using Edison.ServidorDePagos.Procesamiento;
using Edison.ServidorDePagos.ServiciosGrpc;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace Edison.ServidorDePagos;

sealed class Program
{
    private static void AgregarRepositorios(IServiceCollection servicios)
    {
        servicios.AddDbContext<ContextoPagos>(opciones => opciones.UseMySQL(
            Configuracion.Leer(ClavesConfig.CadenaConexionPagos,
                "server=localhost;port=3307;user=edison;password=Edison.2026;database=edison_pagos;")));
        servicios.AddScoped<IRepositorioPagos, RepositorioPagos>();
    }

    private static void AgregarServicios(IServiceCollection servicios)
    {
        servicios.AddScoped<ServicioSesionPagos>();
        servicios.AddScoped<ServicioPagos>();
    }

    private static void AgregarIntegraciones(IServiceCollection servicios)
    {
        servicios.AddGrpcClient<Principal.PrincipalClient>(opciones =>
            opciones.Address = new Uri(Configuracion.Leer(ClavesConfig.DireccionGrpcPrincipal, "http://localhost:8083")));
        servicios.AddScoped<IServidorPrincipal, ServidorPrincipalGrpc>();

        servicios.AddHttpClient<INotificadorPagos, NotificadorPagosWebhook>(cliente =>
        {
            cliente.Timeout = TimeSpan.FromSeconds(10);
            cliente.DefaultRequestHeaders.Add("X-Edison-Token",
                Configuracion.Leer(ClavesConfig.SecretoWebhookPagos, "edison-webhook-dev"));
        });
        servicios.AddHostedService<ReintentadorNotificaciones>();
    }

    private static void AgregarProcesamientoPagos(IServiceCollection servicios)
    {
        servicios.AddHostedService<ProcesadorPagos>();
    }

    private static void AgregarCatalogoEnVivo(IServiceCollection servicios)
    {
        servicios.AddSingleton<DifusorCatalogo>();
        servicios.AgregarConsumidorDeEventos<ConsumidorCatalogo>();
    }

    private static void AgregarAutenticacion(IServiceCollection servicios)
    {
        ConfiguracionJwt jwt = ConfiguracionJwt.DesdeEntorno();
        servicios.AddSingleton(jwt);
        servicios
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opciones =>
            {
                opciones.MapInboundClaims = false;
                opciones.TokenValidationParameters = jwt.ParametrosDeValidacion();
            });
        servicios.AddAuthorization();
    }

    private static void AgregarApi(IServiceCollection servicios)
    {
        servicios.AddCors(opciones =>
        {
            opciones.AddPolicy("Cualquiera", politica => politica
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod());
        });
        servicios.AddControllers()
            .AddJsonOptions(opciones => opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        servicios.AddProblemDetails();
        servicios.AddExceptionHandler<ManejadorExcepciones>();
    }

    static async Task Main(string[] args)
    {
        WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

        int puerto = Configuracion.LeerInt(ClavesConfig.PuertoPagos, 8081);
        int puertoGrpc = Configuracion.LeerInt(ClavesConfig.PuertoGrpcPagos, 8086);
        constructor.WebHost.ConfigureKestrel(opciones =>
        {
            opciones.ListenAnyIP(puerto);
            opciones.ListenAnyIP(puertoGrpc, escucha => escucha.Protocols = HttpProtocols.Http2);
        });
        constructor.Logging.AddFilter("Microsoft", LogLevel.Warning);

        AgregarRepositorios(constructor.Services);
        AgregarServicios(constructor.Services);
        AgregarIntegraciones(constructor.Services);
        AgregarProcesamientoPagos(constructor.Services);
        AgregarCatalogoEnVivo(constructor.Services);
        AgregarAutenticacion(constructor.Services);
        AgregarApi(constructor.Services);
        constructor.Services.AddGrpc();

        await using WebApplication app = constructor.Build();

        using (IServiceScope scope = app.Services.CreateScope())
        {
            ContextoPagos bd = scope.ServiceProvider.GetRequiredService<ContextoPagos>();
            await bd.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
        }

        app.UseExceptionHandler();
        app.UseCors("Cualquiera");
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseWebSockets();
        app.MapControllers();
        app.MapGrpcService<ServicioPagosInternosGrpc>();

        Consola.Info($"Servidor de pagos escuchando en el puerto {puerto} (gRPC interno en {puertoGrpc})");
        await app.RunAsync();
    }
}
