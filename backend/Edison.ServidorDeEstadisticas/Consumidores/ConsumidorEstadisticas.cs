using Edison.Comun;
using Edison.Eventos;
using Edison.Mensajeria;
using Edison.Servicios;
using Edison.ServidorDeEstadisticas.EstadisticasEnVivo;

namespace Edison.ServidorDeEstadisticas.Consumidores;

public sealed class ConsumidorEstadisticas(
    OpcionesRabbit opciones,
    IServiceScopeFactory fabricaScopes,
    DifusorEstadisticas difusor) : ConsumidorEventosBase(opciones)
{
    protected override string NombreCola => NombresMensajeria.ColaEstadisticas;

    protected override async Task ProcesarAsync(string claveDeRuteo, ReadOnlyMemory<byte> cuerpo, CancellationToken ct)
    {
        await using AsyncServiceScope scope = fabricaScopes.CreateAsyncScope();
        ServicioEstadisticas servicio = scope.ServiceProvider.GetRequiredService<ServicioEstadisticas>();

        string? modelo = await AplicarAsync(servicio, claveDeRuteo, cuerpo, ct);

        if (modelo == null)
        {
            Consola.Info($"[{NombreCola}] Se ignora el evento '{claveDeRuteo}'.");
            return;
        }

        difusor.AvisarCambio(modelo);
        Consola.Info($"Estadísticas actualizadas por '{claveDeRuteo}' ({modelo}).");
    }

    private static async Task<string?> AplicarAsync(ServicioEstadisticas servicio, string claveDeRuteo,
        ReadOnlyMemory<byte> cuerpo, CancellationToken ct)
    {
        switch (claveDeRuteo)
        {
            case ClavesDeRuteo.ModeloCreado:
            case ClavesDeRuteo.ModeloModificado:
                ModeloEvento modelo = Deserializar<ModeloEvento>(cuerpo);
                await servicio.RegistrarModeloAsync(modelo.Nombre, ct);
                return modelo.Nombre;

            case ClavesDeRuteo.ModeloEliminado:
                ModeloEliminadoEvento eliminado = Deserializar<ModeloEliminadoEvento>(cuerpo);
                await servicio.MarcarModeloEliminadoAsync(eliminado.Nombre, ct);
                return eliminado.Nombre;

            case ClavesDeRuteo.ReservaConfirmada:
                ReservaConfirmadaEvento confirmada = Deserializar<ReservaConfirmadaEvento>(cuerpo);
                await servicio.RegistrarReservaConfirmadaAsync(confirmada, ct);
                return confirmada.Modelo;

            case ClavesDeRuteo.ReservaCancelada:
                ReservaCanceladaEvento cancelada = Deserializar<ReservaCanceladaEvento>(cuerpo);
                await servicio.RegistrarReservaCanceladaAsync(cancelada, ct);
                return cancelada.Modelo;

            case ClavesDeRuteo.VentaRegistrada:
                VentaRegistradaEvento venta = Deserializar<VentaRegistradaEvento>(cuerpo);
                await servicio.RegistrarVentaAsync(venta, ct);
                return venta.Modelo;

            default:
                return null;
        }
    }
}
