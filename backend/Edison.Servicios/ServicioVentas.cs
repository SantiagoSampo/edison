using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Edison.Eventos;

namespace Edison.Servicios;

public class ServicioVentas(
    IRepositorioReservas repositorioReservas,
    IRepositorioVentas repositorioVentas,
    ServicioAuditoria servicioAuditoria,
    IPublicadorEventos publicadorEventos)
{
    private readonly IRepositorioReservas _repositorioReservas = repositorioReservas;
    private readonly IRepositorioVentas _repositorioVentas = repositorioVentas;
    private readonly ServicioAuditoria _servicioAuditoria = servicioAuditoria;
    private readonly IPublicadorEventos _publicadorEventos = publicadorEventos;

    public async Task<Venta> RegistrarVentaAsync(string idReserva, string idPago, CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            Venta? ventaExistente = await _repositorioVentas.ObtenerPorPagoAsync(idPago, ct);

            if (ventaExistente != null)
            {
                if (ventaExistente.Reserva.Id != idReserva)
                {
                    throw new InvalidOperationException("El pago ya fue utilizado para otra reserva.");
                }

                return ventaExistente;
            }

            Reserva reserva = await _repositorioReservas.ObtenerAsync(idReserva, ct)
                              ?? throw new KeyNotFoundException("La reserva no existe.");

            if (reserva.ReservaEstado == ReservaEstado.Vendido)
            {
                throw new InvalidOperationException("La reserva ya tiene una venta registrada con otro pago.");
            }

            if (reserva.ReservaEstado != ReservaEstado.Confirmado)
            {
                throw new InvalidOperationException("Solo se puede vender una reserva confirmada.");
            }

            DateTime ahora = DateTime.UtcNow;
            reserva.ReservaEstado = ReservaEstado.Vendido;
            reserva.FechaYHoraUltimaActualizacion = ahora;

            Venta venta = new(reserva, idPago, ahora);

            await _repositorioVentas.AgregarAsync(venta, ct);

            await _servicioAuditoria.RegistrarAccionAsync(
                reserva.Reservante,
                EntradaAuditoriaAccion.Venta,
                "Venta",
                venta.Id,
                $"Se registró la venta de la reserva {reserva.Id} con el pago {idPago}.",
                ct);

            _publicadorEventos.Publicar(ClavesDeRuteo.VentaRegistrada, new VentaRegistradaEvento(
                venta.Id,
                reserva.Id,
                venta.IdPago,
                reserva.Reservante.Nombre,
                reserva.Reservado.Nombre,
                reserva.Reservado.Descripcion,
                reserva.Cantidad,
                reserva.PrecioUnitario,
                venta.Importe,
                venta.FechaYHora));

            return venta;
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }
}
