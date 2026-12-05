using Edison.TransferenciaDeDatos.Modelos;
using Edison.Dominio;
using Edison.Eventos;
using Edison.Repositorios.Interfaces;

namespace Edison.Servicios;

public class ServicioEstadisticas(IRepositorioEstadisticas repositorioEstadisticas)
{
    private readonly IRepositorioEstadisticas _repositorioEstadisticas = repositorioEstadisticas;

    public async Task RegistrarModeloAsync(string nombre, CancellationToken ct)
    {
        ModeloEstadistico modelo = await AsegurarModeloAsync(nombre, ct);

        if (modelo.Eliminado)
        {
            modelo.Eliminado = false;
            await _repositorioEstadisticas.ActualizarModeloAsync(modelo, ct);
        }
    }

    public async Task MarcarModeloEliminadoAsync(string nombre, CancellationToken ct)
    {
        ModeloEstadistico? modelo = await _repositorioEstadisticas.ObtenerModeloAsync(nombre, ct);

        if (modelo == null || modelo.Eliminado)
        {
            return;
        }

        modelo.Eliminado = true;
        await _repositorioEstadisticas.ActualizarModeloAsync(modelo, ct);
    }

    public async Task RegistrarReservaConfirmadaAsync(ReservaConfirmadaEvento evento, CancellationToken ct)
    {
        await AsegurarModeloAsync(evento.Modelo, ct);

        if (await _repositorioEstadisticas.ObtenerReservaAsync(evento.IdReserva, ct) != null)
        {
            return;
        }

        await _repositorioEstadisticas.AgregarReservaAsync(new ReservaEstadistica(
            evento.IdReserva, evento.Modelo, evento.Cantidad, evento.Importe, evento.OcurridoUtc), ct);
    }

    public async Task RegistrarReservaCanceladaAsync(ReservaCanceladaEvento evento, CancellationToken ct)
    {
        ReservaEstadistica? reserva = await _repositorioEstadisticas.ObtenerReservaAsync(evento.IdReserva, ct);

        if (reserva == null || reserva.Cancelada)
        {
            return;
        }

        reserva.Cancelada = true;
        await _repositorioEstadisticas.ActualizarReservaAsync(reserva, ct);
    }

    public async Task RegistrarVentaAsync(VentaRegistradaEvento evento, CancellationToken ct)
    {
        await AsegurarModeloAsync(evento.Modelo, ct);

        if (await _repositorioEstadisticas.ExisteVentaAsync(evento.IdVenta, ct))
        {
            return;
        }

        await _repositorioEstadisticas.AgregarVentaAsync(new VentaEstadistica(
            evento.IdVenta, evento.IdReserva, evento.Modelo, evento.Cantidad, evento.Importe,
            evento.FechaVentaUtc), ct);
    }

    public async Task<List<string>> ObtenerModelosAsync(CancellationToken ct)
    {
        List<ModeloEstadistico> modelos = await _repositorioEstadisticas.ObtenerModelosAsync(ct);
        return modelos.Where(m => !m.Eliminado).Select(m => m.Nombre).ToList();
    }

    public async Task<EstadisticasModeloDto> ObtenerDeModeloAsync(string nombre, CancellationToken ct)
    {
        if (await _repositorioEstadisticas.ObtenerModeloAsync(nombre, ct) == null)
        {
            throw new KeyNotFoundException($"No hay estadísticas del modelo '{nombre}'.");
        }

        int reservasConfirmadas = await _repositorioEstadisticas.ContarReservasConfirmadasAsync(nombre, ct);
        List<VentaEstadistica> ventas = await _repositorioEstadisticas.ObtenerVentasAsync(nombre, null, null, ct);

        return new EstadisticasModeloDto(
            nombre,
            reservasConfirmadas,
            ventas.Count,
            ventas.Sum(v => (long)v.Cantidad),
            ventas.Sum(v => v.Importe));
    }

    public async Task<EstadisticasGeneralesDto> ObtenerGeneralesAsync(FiltroEstadisticasDto filtro, CancellationToken ct)
    {
        if (filtro.Desde >= filtro.Hasta)
        {
            throw new ArgumentException("La fecha 'desde' debe ser anterior a 'hasta'.");
        }

        if (filtro.CantidadRanking is <= 0)
        {
            throw new ArgumentException("El ranking debe tener al menos una posición.");
        }

        List<VentaEstadistica> ventas =
            await _repositorioEstadisticas.ObtenerVentasAsync(filtro.Modelo, filtro.Desde, filtro.Hasta, ct);

        List<PosicionRankingDto> ranking = ventas
            .GroupBy(v => v.Modelo)
            .Select(grupo => new
            {
                Modelo = grupo.Key,
                Unidades = grupo.Sum(v => (long)v.Cantidad),
                Ventas = grupo.Count(),
                Total = grupo.Sum(v => v.Importe)
            })
            .OrderByDescending(x => x.Unidades)
            .ThenByDescending(x => x.Total)
            .ThenBy(x => x.Modelo)
            .Take(filtro.CantidadRanking ?? int.MaxValue)
            .Select((x, indice) => new PosicionRankingDto(indice + 1, x.Modelo, x.Unidades, x.Ventas, x.Total))
            .ToList();

        return new EstadisticasGeneralesDto(
            ventas.Count,
            ventas.Sum(v => (long)v.Cantidad),
            ventas.Sum(v => v.Importe),
            ranking);
    }

    private async Task<ModeloEstadistico> AsegurarModeloAsync(string nombre, CancellationToken ct)
    {
        ModeloEstadistico? modelo = await _repositorioEstadisticas.ObtenerModeloAsync(nombre, ct);

        if (modelo != null)
        {
            return modelo;
        }

        modelo = new ModeloEstadistico(nombre);
        await _repositorioEstadisticas.AgregarModeloAsync(modelo, ct);
        return modelo;
    }
}
