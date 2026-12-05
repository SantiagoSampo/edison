using Edison.Dominio.Enums;

namespace Edison.Dominio;

public class EntradaAuditoria
{
    private EntradaAuditoria()
    {
    }

    public EntradaAuditoria(Usuario actor,
        DateTime fechaYHora,
        EntradaAuditoriaAccion accion,
        string entidadAfectada,
        string concepto,
        string detalles)
    {
        Actor = actor;
        FechaYHora = fechaYHora;
        Accion = accion;
        EntidadAfectada = entidadAfectada;
        Concepto = concepto;
        Detalles = detalles;
    }

    public Usuario Actor { get; init; } = null!;
    public DateTime FechaYHora { get; init; }
    public EntradaAuditoriaAccion Accion { get; init; }
    public string EntidadAfectada { get; init; } = null!;
    public string Concepto { get; init; } = null!;
    public string Detalles { get; init; } = null!;
}
