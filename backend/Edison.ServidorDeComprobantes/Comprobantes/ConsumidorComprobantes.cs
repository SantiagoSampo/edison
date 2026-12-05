using Edison.Comun;
using Edison.Eventos;
using Edison.Mensajeria;
using Edison.ServidorDeComprobantes.Config;
using Edison.ServidorDeComprobantes.Notificaciones;

namespace Edison.ServidorDeComprobantes.Comprobantes;

public sealed class ConsumidorComprobantes(
    OpcionesRabbit opcionesRabbit,
    OpcionesComprobantes opciones,
    AlmacenComprobantes almacen,
    INotificadorComprobantes notificador) : ConsumidorEventosBase(opcionesRabbit)
{
    private static readonly string Instancia = Environment.MachineName;

    protected override string NombreCola => NombresMensajeria.ColaComprobantes;

    protected override async Task ProcesarAsync(string claveDeRuteo, ReadOnlyMemory<byte> cuerpo, CancellationToken ct)
    {
        if (claveDeRuteo != ClavesDeRuteo.VentaRegistrada)
        {
            Consola.Info($"[{Instancia}] Se ignora el evento '{claveDeRuteo}'.");
            return;
        }

        VentaRegistradaEvento venta = Deserializar<VentaRegistradaEvento>(cuerpo);

        if (almacen.Existe(venta.IdVenta))
        {
            Consola.Info($"[{Instancia}] El comprobante de la venta {venta.IdVenta} ya existe: se ignora el duplicado.");
            return;
        }

        Consola.Info($"[{Instancia}] Generando el comprobante de la venta {venta.IdVenta} " +
                     $"({venta.Modelo}, comprador {venta.Comprador})...");

        await Task.Delay(opciones.DemoraGeneracion, ct);

        bool generado = await almacen.GuardarAsync(venta.IdVenta, new DocumentoComprobanteVenta(venta), ct);

        if (!generado)
        {
            Consola.Info($"[{Instancia}] Otra instancia terminó primero el comprobante de la venta {venta.IdVenta}.");
            return;
        }

        string ruta = almacen.Ruta(venta.IdVenta);
        Consola.Info($"[{Instancia}] Comprobante listo: {ruta}");

        await notificador.NotificarAsync(new ComprobanteGenerado(
            venta.IdVenta,
            venta.Modelo,
            venta.Comprador,
            venta.Cantidad,
            venta.Importe,
            venta.FechaVentaUtc,
            Path.GetFileName(ruta)), ct);
    }
}
