using Edison.Eventos;

namespace Edison.Mensajeria;

public static class NombresMensajeria
{
    public const string Exchange = "edison.eventos";
    public const string ExchangeMuertos = "edison.eventos.muertos";
    public const string ColaMuertos = "edison.muertos";

    public const string ColaWebCatalogo = "edison.web.catalogo";
    public const string ColaEstadisticas = "edison.estadisticas";
    public const string ColaComprobantes = "edison.comprobantes";

    public static readonly IReadOnlyDictionary<string, string[]> Suscripciones = new Dictionary<string, string[]>
    {
        [ColaWebCatalogo] = [ClavesDeRuteo.TodosLosModelos, ClavesDeRuteo.TodasLasReservas],
        [ColaEstadisticas] = [ClavesDeRuteo.TodosLosModelos, ClavesDeRuteo.TodasLasReservas, ClavesDeRuteo.VentaRegistrada],
        [ColaComprobantes] = [ClavesDeRuteo.VentaRegistrada]
    };
}
