using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;
using Edison.Servicios.Interfaces;
using Edison.Eventos;

namespace Edison.Servicios;

public class ServicioReservas(
    IRepositorioReservas repositorioReservas,
    IRepositorioUsuarios repositorioUsuarios,
    ServicioModelos servicioModelos,
    ServicioAuditoria servicioAuditoria,
    ProgramadorReservas programadorReservas,
    IServicioComprobantes servicioComprobantes,
    IPublicadorEventos publicadorEventos,
    IServidorPagos servidorPagos)
{
    private readonly IRepositorioReservas _repositorioReservas = repositorioReservas;
    private readonly IRepositorioUsuarios _repositorioUsuarios = repositorioUsuarios;
    private readonly ServicioModelos _servicioModelos = servicioModelos;
    private readonly ServicioAuditoria _servicioAuditoria = servicioAuditoria;
    private readonly ProgramadorReservas _programadorReservas = programadorReservas;
    private readonly IServicioComprobantes _servicioComprobantes = servicioComprobantes;
    private readonly IPublicadorEventos _publicadorEventos = publicadorEventos;
    private readonly IServidorPagos _servidorPagos = servidorPagos;

    public async Task<Reserva> SolicitarReservaAsync(Usuario reservante, string nombreModelo, uint cantidadSolicitada,
        CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            Modelo modeloAReservar = await _servicioModelos.ObtenerModeloExistenteSinLockAsync(nombreModelo, ct);

            ValidarCantidadReserva(cantidadSolicitada);

            if (!EsPrecioUnitarioValido(modeloAReservar.Precio, cantidadSolicitada, out decimal precioUnitario))
            {
                throw new ArgumentException("El importe de la reserva supera el máximo admitido para el comprobante.");
            }

            uint unidadesDisponibles = await _servicioModelos.ObtenerUnidadesDisponiblesSinLockAsync(modeloAReservar, ct);

            if (unidadesDisponibles < cantidadSolicitada)
            {
                throw new Exception($"No hay unidades disponibles del modelo {modeloAReservar.Nombre}.");
            }

            DateTime momentoDeReserva = DateTime.UtcNow;

            Reserva reserva = new Reserva(
                reservante,
                modeloAReservar,
                momentoDeReserva,
                momentoDeReserva,
                cantidadSolicitada,
                precioUnitario,
                ReservaEstado.Pendiente);

            await _repositorioReservas.AgregarAsync(reserva, ct);

            await _servicioAuditoria.RegistrarAccionAsync(
                reservante,
                EntradaAuditoriaAccion.Reserva,
                "Reserva",
                reserva.Id,
                $"Se solicitó la reserva de {cantidadSolicitada} unidad(es) del modelo {modeloAReservar.Nombre}.",
                ct);

            _programadorReservas.Programar(reserva, _repositorioReservas.SegundosParaProcesarReserva);

            return reserva;
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task ProcesarReservaAsync(string idReserva, CancellationToken ct = default)
    {
        Reserva? reservaConfirmada = null;

        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            Reserva? reserva = await _repositorioReservas.ObtenerAsync(idReserva, ct);

            if (reserva == null)
            {
                throw new Exception("La reserva no existe.");
            }

            if (reserva.ReservaEstado != ReservaEstado.Pendiente)
            {
                return;
            }

            uint unidadesDisponibles = await _servicioModelos.ObtenerUnidadesDisponiblesSinLockAsync(reserva.Reservado, ct);

            if (unidadesDisponibles >= reserva.Cantidad)
            {
                reserva.ReservaEstado = ReservaEstado.Confirmado;
            }
            else
            {
                reserva.ReservaEstado = ReservaEstado.Rechazado;
            }

            reserva.FechaYHoraUltimaActualizacion = DateTime.UtcNow;
            await _repositorioReservas.ActualizarAsync(reserva, ct);

            if (reserva.ReservaEstado == ReservaEstado.Confirmado)
            {
                await _servicioAuditoria.RegistrarAccionAsync(
                    reserva.Reservante,
                    EntradaAuditoriaAccion.Compra,
                    "Reserva",
                    reserva.Id,
                    $"Se confirmó la compra de {reserva.Cantidad} unidad(es) del modelo {reserva.Reservado.Nombre}.",
                    ct);

                _publicadorEventos.Publicar(ClavesDeRuteo.ReservaConfirmada, new ReservaConfirmadaEvento(
                    reserva.Id,
                    reserva.Reservante.Nombre,
                    reserva.Reservado.Nombre,
                    reserva.Cantidad,
                    reserva.PrecioUnitario,
                    reserva.Importe,
                    await _servicioModelos.ObtenerUnidadesDisponiblesSinLockAsync(reserva.Reservado, ct)));

                reservaConfirmada = reserva;
            }
        }
        finally
        {
            Candados.StockYReservas.Release();
        }

        if (reservaConfirmada != null)
        {
            await _servicioComprobantes.GuardarAsync(reservaConfirmada, ct);
        }
    }

    public async Task CancelarReservaAsync(string idReserva, Usuario usuarioActual, CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            Reserva? reserva = await _repositorioReservas.ObtenerAsync(idReserva, ct);

            if (reserva == null)
            {
                throw new Exception("La reserva no existe.");
            }

            if (reserva.Reservante.Nombre != usuarioActual.Nombre)
            {
                throw new Exception("El usuario no puede cancelar esta reserva.");
            }

            if (reserva.ReservaEstado == ReservaEstado.Rechazado)
            {
                throw new Exception("No se puede cancelar una reserva rechazada.");
            }

            if (reserva.ReservaEstado == ReservaEstado.Vendido)
            {
                throw new Exception("No se puede cancelar una reserva que ya fue pagada.");
            }

            if (reserva.ReservaEstado == ReservaEstado.Cancelado)
            {
                throw new Exception("La reserva ya está cancelada.");
            }

            if (reserva.ReservaEstado == ReservaEstado.Confirmado &&
                await _servidorPagos.TienePagoVigenteAsync(idReserva, ct))
            {
                throw new Exception("No se puede cancelar una reserva que tiene un pago asociado.");
            }

            ReservaEstado estadoAnterior = reserva.ReservaEstado;
            reserva.ReservaEstado = ReservaEstado.Cancelado;
            reserva.FechaYHoraUltimaActualizacion = DateTime.UtcNow;
            await _repositorioReservas.ActualizarAsync(reserva, ct);

            _programadorReservas.Cancelar(idReserva);

            _publicadorEventos.Publicar(ClavesDeRuteo.ReservaCancelada, new ReservaCanceladaEvento(
                reserva.Id,
                reserva.Reservante.Nombre,
                reserva.Reservado.Nombre,
                reserva.Cantidad,
                estadoAnterior.ToString(),
                await _servicioModelos.ObtenerUnidadesDisponiblesSinLockAsync(reserva.Reservado, ct)));
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task<Reserva?> ObtenerReservaAsync(string idReserva, CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            return await _repositorioReservas.ObtenerAsync(idReserva, ct);
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task<List<Reserva>> ObtenerReservasDeUsuarioAsync(Usuario usuario, CancellationToken ct = default)
    {
        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            return await _repositorioReservas.ObtenerPorUsuarioAsync(usuario, ct);
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task<List<Reserva>> ObtenerReservasConfirmadasDeUsuarioAsync(string nombreUsuario,
        CancellationToken ct = default)
    {
        Usuario? usuario;

        await Candados.Usuarios.WaitAsync(ct);
        try
        {
            usuario = await _repositorioUsuarios.ObtenerAsync(nombreUsuario, ct);
        }
        finally
        {
            Candados.Usuarios.Release();
        }

        if (usuario == null)
        {
            throw new KeyNotFoundException("El usuario no existe.");
        }

        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            List<Reserva> reservas = await _repositorioReservas.ObtenerPorUsuarioAsync(usuario, ct);
            return reservas.Where(r => r.ReservaEstado == ReservaEstado.Confirmado).ToList();
        }
        finally
        {
            Candados.StockYReservas.Release();
        }
    }

    public async Task<string> ObtenerComprobanteAsync(string idReserva, Usuario usuarioActual, CancellationToken ct = default)
    {
        Reserva? reserva;

        await Candados.StockYReservas.WaitAsync(ct);
        try
        {
            reserva = await _repositorioReservas.ObtenerAsync(idReserva, ct);

            if (reserva == null)
            {
                throw new Exception("La reserva no existe.");
            }

            if (reserva.Reservante.Nombre != usuarioActual.Nombre)
            {
                throw new Exception("El usuario no puede descargar el comprobante de esta reserva.");
            }

            if (reserva.ReservaEstado is not (ReservaEstado.Confirmado or ReservaEstado.Vendido))
            {
                throw new Exception("Solo se puede descargar el comprobante de una reserva confirmada o vendida.");
            }
        }
        finally
        {
            Candados.StockYReservas.Release();
        }

        return _servicioComprobantes.Obtener(reserva.Id);
    }

    private static bool EsPrecioUnitarioValido(double precio, uint cantidad, out decimal precioUnitario)
    {
        try
        {
            precioUnitario = Math.Round((decimal)precio, 2, MidpointRounding.AwayFromZero);
            _ = precioUnitario * cantidad;
            return true;
        }
        catch (OverflowException)
        {
            precioUnitario = 0;
            return false;
        }
    }

    public static void ValidarCantidadReserva(uint cantidad)
    {
        if (cantidad < 1)
        {
            throw new ArgumentException("La cantidad de la reserva debe ser mayor a cero.");
        }
    }
}
