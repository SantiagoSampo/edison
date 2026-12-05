using System.Collections.Concurrent;

namespace Edison.ServidorDeEstadisticas.EstadisticasEnVivo;

public sealed class DifusorEstadisticas
{
    private readonly ConcurrentDictionary<Guid, SuscripcionModelo> _suscripciones = new();

    public int CantidadSuscriptos => _suscripciones.Count;

    public SuscripcionModelo Suscribir(string modelo)
    {
        SuscripcionModelo suscripcion = new(modelo);
        _suscripciones[suscripcion.Id] = suscripcion;
        return suscripcion;
    }

    public void Desuscribir(SuscripcionModelo suscripcion)
    {
        _suscripciones.TryRemove(suscripcion.Id, out _);
        suscripcion.Cambios.Writer.TryComplete();
    }

    public void AvisarCambio(string modelo)
    {
        foreach (SuscripcionModelo suscripcion in _suscripciones.Values)
        {
            if (suscripcion.Modelo == modelo)
            {
                suscripcion.Cambios.Writer.TryWrite(true);
            }
        }
    }
}
