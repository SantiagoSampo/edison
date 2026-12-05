using Edison.Dominio.Enums;
using Edison.Dominio;
using Edison.Repositorios.Interfaces;

namespace Edison.Servicios;

public class ServicioAuditoria(IRepositorioAuditoria repositorioAuditoria)
{
    private readonly IRepositorioAuditoria _repositorioAuditoria = repositorioAuditoria;

    public async Task RegistrarAccionAsync(
        Usuario actor,
        EntradaAuditoriaAccion accion,
        string entidadAfectada,
        string concepto,
        string detalles,
        CancellationToken ct = default)
    {
        EntradaAuditoria entradaAuditoria = new EntradaAuditoria(
            actor,
            DateTime.UtcNow,
            accion,
            entidadAfectada,
            concepto,
            detalles);

        await Candados.Auditoria.WaitAsync(ct);
        try
        {
            await _repositorioAuditoria.AgregarAsync(entradaAuditoria, ct);
        }
        finally
        {
            Candados.Auditoria.Release();
        }
    }

    public async Task<List<EntradaAuditoria>> ObtenerEntradasDeUsuarioAsync(Usuario usuario, CancellationToken ct = default)
    {
        await Candados.Auditoria.WaitAsync(ct);
        try
        {
            List<EntradaAuditoria> entradas = await _repositorioAuditoria.ObtenerPorUsuarioAsync(usuario, ct);
            return [.. entradas.OrderByDescending(entrada => entrada.FechaYHora)];
        }
        finally
        {
            Candados.Auditoria.Release();
        }
    }
}
