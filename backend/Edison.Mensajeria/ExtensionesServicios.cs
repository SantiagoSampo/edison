using Edison.Eventos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Edison.Mensajeria;

public static class ExtensionesServicios
{
    public static IServiceCollection AgregarPublicacionDeEventos(this IServiceCollection servicios)
    {
        AgregarOpcionesRabbit(servicios);
        servicios.AddSingleton<ColaEventos>();
        servicios.AddSingleton<IPublicadorEventos>(proveedor => proveedor.GetRequiredService<ColaEventos>());
        servicios.AddHostedService<PublicadorRabbit>();
        return servicios;
    }

    public static IServiceCollection AgregarConsumidorDeEventos<TConsumidor>(this IServiceCollection servicios)
        where TConsumidor : ConsumidorEventosBase
    {
        AgregarOpcionesRabbit(servicios);
        servicios.AddHostedService<TConsumidor>();
        return servicios;
    }

    private static void AgregarOpcionesRabbit(IServiceCollection servicios)
    {
        servicios.TryAddSingleton(_ => OpcionesRabbit.DesdeConfiguracion());
    }
}
