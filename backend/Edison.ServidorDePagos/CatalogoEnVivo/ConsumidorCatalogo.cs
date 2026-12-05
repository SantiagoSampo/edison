using Edison.Comun;
using Edison.TransferenciaDeDatos.Modelos;
using Edison.Eventos;
using Edison.Mensajeria;

namespace Edison.ServidorDePagos.CatalogoEnVivo;

public sealed class ConsumidorCatalogo(OpcionesRabbit opciones, DifusorCatalogo difusor)
    : ConsumidorEventosBase(opciones)
{
    protected override string NombreCola => NombresMensajeria.ColaWebCatalogo;

    protected override async Task ProcesarAsync(string claveDeRuteo, ReadOnlyMemory<byte> cuerpo, CancellationToken ct)
    {
        CambioCatalogoDto? cambio = ACambio(claveDeRuteo, cuerpo);

        if (cambio == null)
        {
            Consola.Info($"[{NombreCola}] Se ignora el evento '{claveDeRuteo}': no cambia el catálogo.");
            return;
        }

        await difusor.DifundirAsync(cambio, ct);
        Consola.Info($"Cambio de catálogo '{claveDeRuteo}' ({cambio.Nombre}) enviado a " +
                     $"{difusor.CantidadConectados} navegador(es).");
    }

    private static CambioCatalogoDto? ACambio(string claveDeRuteo, ReadOnlyMemory<byte> cuerpo)
    {
        switch (claveDeRuteo)
        {
            case ClavesDeRuteo.ModeloCreado:
            case ClavesDeRuteo.ModeloModificado:
                ModeloEvento modelo = Deserializar<ModeloEvento>(cuerpo);
                return new CambioCatalogoDto(claveDeRuteo, modelo.Nombre, modelo.Descripcion, modelo.Precio,
                    modelo.UnidadesDisponibles, modelo.FechaEntrega.ToUniversalTime());

            case ClavesDeRuteo.ModeloEliminado:
                ModeloEliminadoEvento eliminado = Deserializar<ModeloEliminadoEvento>(cuerpo);
                return new CambioCatalogoDto(claveDeRuteo, eliminado.Nombre, null, null, null, null);

            case ClavesDeRuteo.ReservaConfirmada:
                ReservaConfirmadaEvento confirmada = Deserializar<ReservaConfirmadaEvento>(cuerpo);
                return new CambioCatalogoDto(claveDeRuteo, confirmada.Modelo, null, null,
                    confirmada.UnidadesDisponiblesModelo, null);

            case ClavesDeRuteo.ReservaCancelada:
                ReservaCanceladaEvento cancelada = Deserializar<ReservaCanceladaEvento>(cuerpo);
                return new CambioCatalogoDto(claveDeRuteo, cancelada.Modelo, null, null,
                    cancelada.UnidadesDisponiblesModelo, null);

            default:
                return null;
        }
    }
}
