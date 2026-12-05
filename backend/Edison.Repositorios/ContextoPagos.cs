using Edison.Dominio;
using Edison.Repositorios.Configuraciones;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public sealed class ContextoPagos(DbContextOptions<ContextoPagos> opciones) : DbContext(opciones)
{
    public DbSet<Pago> Pagos => Set<Pago>();

    protected override void OnModelCreating(ModelBuilder constructorModelo)
    {
        constructorModelo.ApplyConfiguration(new ConfiguracionPago());
    }
}
