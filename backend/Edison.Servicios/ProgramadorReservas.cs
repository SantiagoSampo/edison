using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Edison.Comun;

namespace Edison.Servicios;

public sealed class ProgramadorReservas(IServiceScopeFactory fabricaAlcances)
{
    private readonly object _candado = new();
    private readonly Dictionary<string, CancellationTokenSource> _pendientes = new();

    public void Programar(Reserva reserva, int segundosDeEspera)
    {
        DateTime momento = reserva.FechaYHoraCreacion.AddSeconds(segundosDeEspera);

        lock (_candado)
        {
            if (_pendientes.ContainsKey(reserva.Id))
            {
                return;
            }

            CancellationTokenSource cts = new();
            _pendientes.Add(reserva.Id, cts);
            _ = ProcesarCuandoCorrespondaAsync(reserva.Id, momento, cts);
        }
    }

    public void Cancelar(string idReserva)
    {
        lock (_candado)
        {
            if (_pendientes.TryGetValue(idReserva, out CancellationTokenSource? cts))
            {
                cts.Cancel();
            }
        }
    }

    public async Task ReprogramarPendientesAsync(CancellationToken ct = default)
    {
        await using AsyncServiceScope alcance = fabricaAlcances.CreateAsyncScope();
        IRepositorioReservas repositorio = alcance.ServiceProvider.GetRequiredService<IRepositorioReservas>();

        foreach (Reserva reserva in await repositorio.ObtenerTodosAsync(ct))
        {
            if (reserva.ReservaEstado == ReservaEstado.Pendiente)
            {
                Programar(reserva, repositorio.SegundosParaProcesarReserva);
            }
        }
    }

    private async Task ProcesarCuandoCorrespondaAsync(string idReserva, DateTime momento, CancellationTokenSource cts)
    {
        CancellationToken token = cts.Token;

        try
        {
            await Task.Yield();
            TimeSpan espera = momento - DateTime.UtcNow;
            if (espera < TimeSpan.Zero)
            {
                espera = TimeSpan.Zero;
            }

            await Task.Delay(espera, token);
            token.ThrowIfCancellationRequested();

            await using AsyncServiceScope alcance = fabricaAlcances.CreateAsyncScope();
            ServicioReservas servicio = alcance.ServiceProvider.GetRequiredService<ServicioReservas>();
            await servicio.ProcesarReservaAsync(idReserva, CancellationToken.None);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception e)
        {
            Consola.Error($"Error al procesar la reserva {idReserva}: {e}");
        }
        finally
        {
            lock (_candado)
            {
                _pendientes.Remove(idReserva);
                cts.Dispose();
            }
        }
    }
}
