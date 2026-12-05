using Edison.Comun;
using Edison.Contratos.Grpc;
using Grpc.Core;

namespace Edison.ClienteAdministrativo.Pantallas;

public sealed class PantallaModeloEnVivo(Estadisticas.EstadisticasClient cliente, IPantalla volver) : IPantalla
{
    public async Task<IPantalla?> MostrarAsync()
    {
        Consola.ImprimirEncabezado("ESTADÍSTICAS DE MODELO EN VIVO");

        try
        {
            string? modelo = await ElegirModeloAsync();

            if (modelo != null)
            {
                await SeguirAsync(modelo);
            }
        }
        catch (RpcException e)
        {
            Consola.Error(Formato.Error(e));
        }

        return volver;
    }

    private async Task<string?> ElegirModeloAsync()
    {
        RespuestaModelos respuesta = await cliente.ObtenerModelosAsync(new SolicitudModelos());

        if (respuesta.Modelos.Count == 0)
        {
            Consola.Info("Todavía no hay modelos con estadísticas.");
            return null;
        }

        for (int i = 0; i < respuesta.Modelos.Count; i++)
        {
            Consola.Imprimir($"{i + 1}. {respuesta.Modelos[i]}");
        }

        int? opcion = Consola.PedirEntero("Número de modelo");

        if (opcion is null || opcion < 1 || opcion > respuesta.Modelos.Count)
        {
            Consola.Error(Consola.ErrorOpcionInvalida);
            return null;
        }

        return respuesta.Modelos[opcion.Value - 1];
    }

    private async Task SeguirAsync(string modelo)
    {
        Consola.Info($"Siguiendo '{modelo}' en vivo. Presione cualquier tecla para volver al menú.");

        using CancellationTokenSource cancelacion = new();
        using AsyncServerStreamingCall<EstadisticasModelo> llamada = cliente.SeguirEstadisticasModelo(
            new SolicitudEstadisticasModelo { Modelo = modelo }, cancellationToken: cancelacion.Token);

        Task lectura = MostrarActualizacionesAsync(llamada.ResponseStream, cancelacion.Token);
        Task<ConsoleKeyInfo> tecla = Task.Run(() => Console.ReadKey(intercept: true));

        if (await Task.WhenAny(lectura, tecla) == tecla)
        {
            cancelacion.Cancel();
        }

        try
        {
            await lectura;
        }
        catch (Exception e) when (cancelacion.IsCancellationRequested &&
                                  e is OperationCanceledException or RpcException { StatusCode: StatusCode.Cancelled })
        {
            Consola.Info($"Se dejó de seguir el modelo '{modelo}'.");
            return;
        }
        catch (RpcException e)
        {
            Consola.Error(Formato.Error(e));
        }

        Consola.Imprimir("Presione cualquier tecla para volver al menú...");
        await tecla;
    }

    private static async Task MostrarActualizacionesAsync(IAsyncStreamReader<EstadisticasModelo> flujo,
        CancellationToken ct)
    {
        await foreach (EstadisticasModelo estadisticas in flujo.ReadAllAsync(ct))
        {
            Redibujar(estadisticas);
        }
    }

    private static void Redibujar(EstadisticasModelo estadisticas)
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        Consola.ImprimirEncabezado("ESTADÍSTICAS DE MODELO EN VIVO");
        Consola.ImprimirSubencabezado($"{estadisticas.Modelo} · actualizado {DateTime.Now:HH:mm:ss}");
        Consola.ImprimirTabla([
            ["RESERVAS CONFIRMADAS", estadisticas.ReservasConfirmadas.ToString()],
            ["VENTAS ACREDITADAS", estadisticas.VentasAcreditadas.ToString()],
            ["UNIDADES VENDIDAS", estadisticas.UnidadesVendidas.ToString()],
            ["TOTAL FACTURADO", Formato.Importe(estadisticas.TotalFacturado)]
        ]);
        Consola.Imprimir("Presione cualquier tecla para volver al menú.");
    }
}
