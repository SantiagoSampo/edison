using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Edison.Servicios.Interfaces;
using Edison.TransferenciaDeDatos.Modelos;
using Edison.Comun;

namespace Edison.Servicios;

public class ServicioPagos(
    IRepositorioPagos repositorioPagos,
    IServidorPrincipal servidorPrincipal,
    INotificadorPagos notificadorPagos)
{
    private readonly IRepositorioPagos _repositorioPagos = repositorioPagos;
    private readonly IServidorPrincipal _servidorPrincipal = servidorPrincipal;
    private readonly INotificadorPagos _notificadorPagos = notificadorPagos;

    public async Task<Pago> RegistrarAsync(string idReserva, string usuario, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idReserva))
        {
            throw new ArgumentException("Debe indicar la reserva a pagar.");
        }

        ReservaParaPagoDto reserva = await _servidorPrincipal.ObtenerReservaParaPagoAsync(idReserva, ct);

        if (reserva.Reservante != usuario)
        {
            throw new UnauthorizedAccessException("La reserva no pertenece al usuario autenticado.");
        }

        if (reserva.Estado != nameof(ReservaEstado.Confirmado))
        {
            throw new InvalidOperationException(
                $"Solo se pueden pagar reservas confirmadas. Estado actual: {reserva.Estado}.");
        }

        await Candados.Pagos.WaitAsync(ct);
        try
        {
            if (await _repositorioPagos.ExistePagoVigenteAsync(idReserva, ct))
            {
                throw new InvalidOperationException("La reserva ya tiene un pago pendiente o acreditado.");
            }

            Pago pago = new(idReserva, usuario, reserva.Importe, DateTime.UtcNow);
            await _repositorioPagos.AgregarAsync(pago, ct);

            return pago;
        }
        finally
        {
            Candados.Pagos.Release();
        }
    }

    public async Task<Pago> ProcesarPendienteAsync(string idPago, bool acreditar, CancellationToken ct)
    {
        Pago pago;

        await Candados.Pagos.WaitAsync(ct);
        try
        {
            pago = await _repositorioPagos.ObtenerAsync(idPago, ct)
                   ?? throw new KeyNotFoundException("El pago no existe.");

            if (pago.Estado != PagoEstado.Pendiente)
            {
                throw new InvalidOperationException($"El pago ya fue procesado ({pago.Estado}).");
            }

            if (acreditar && !await ReservaSigueConfirmadaAsync(pago.IdReserva, ct))
            {
                Consola.Info($"La reserva {pago.IdReserva} ya no está confirmada, se rechaza el pago {pago.Id}.");
                acreditar = false;
            }

            pago.Estado = acreditar ? PagoEstado.Acreditado : PagoEstado.Rechazado;
            pago.FechaProcesado = DateTime.UtcNow;
            await _repositorioPagos.ActualizarAsync(pago, ct);
        }
        finally
        {
            Candados.Pagos.Release();
        }

        if (pago.Estado == PagoEstado.Acreditado)
        {
            await _notificadorPagos.NotificarAsync(pago, ct);
            await _repositorioPagos.ActualizarAsync(pago, ct);
        }

        return pago;
    }

    public Task<Pago> ObtenerAsync(string idPago, string usuario, CancellationToken ct)
    {
        return ObtenerPropioAsync(idPago, usuario, ct);
    }

    public Task<bool> TienePagoVigenteAsync(string idReserva, CancellationToken ct)
    {
        return _repositorioPagos.ExistePagoVigenteAsync(idReserva, ct);
    }

    public Task<List<Pago>> ObtenerDelUsuarioAsync(string usuario, CancellationToken ct)
    {
        return _repositorioPagos.ObtenerPorUsuarioAsync(usuario, ct);
    }

    public Task<List<Pago>> ObtenerPorReservaAsync(string idReserva, string usuario, CancellationToken ct)
    {
        return _repositorioPagos.ObtenerPorReservaAsync(idReserva, usuario, ct);
    }

    public async Task<List<ReservaConfirmadaDto>> ObtenerReservasConfirmadasAsync(string usuario, CancellationToken ct)
    {
        List<ReservaConfirmadaDto> reservas = await _servidorPrincipal.ObtenerReservasConfirmadasAsync(usuario, ct);
        HashSet<string> conPagoVigente =
            [.. await _repositorioPagos.ObtenerReservasConPagoVigenteAsync(usuario, ct)];

        return reservas.Where(reserva => !conPagoVigente.Contains(reserva.Id)).ToList();
    }

    private async Task<bool> ReservaSigueConfirmadaAsync(string idReserva, CancellationToken ct)
    {
        try
        {
            ReservaParaPagoDto reserva = await _servidorPrincipal.ObtenerReservaParaPagoAsync(idReserva, ct);
            return reserva.Estado == nameof(ReservaEstado.Confirmado);
        }
        catch (KeyNotFoundException)
        {
            return false;
        }
    }

    private async Task<Pago> ObtenerPropioAsync(string idPago, string usuario, CancellationToken ct)
    {
        Pago pago = await _repositorioPagos.ObtenerAsync(idPago, ct)
                    ?? throw new KeyNotFoundException("El pago no existe.");

        if (pago.Usuario != usuario)
        {
            throw new UnauthorizedAccessException("El pago no pertenece al usuario autenticado.");
        }

        return pago;
    }
}
