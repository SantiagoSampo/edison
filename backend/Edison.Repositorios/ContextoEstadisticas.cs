using Edison.Dominio;
using Edison.Repositorios.Configuraciones;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public sealed class ContextoEstadisticas(DbContextOptions<ContextoEstadisticas> opciones) : DbContext(opciones)
{
    public DbSet<ModeloEstadistico> Modelos => Set<ModeloEstadistico>();
    public DbSet<ReservaEstadistica> Reservas => Set<ReservaEstadistica>();
    public DbSet<VentaEstadistica> Ventas => Set<VentaEstadistica>();

    protected override void OnModelCreating(ModelBuilder constructorModelo)
    {
        constructorModelo.ApplyConfiguration(new ConfiguracionModeloEstadistico());
        constructorModelo.ApplyConfiguration(new ConfiguracionReservaEstadistica());
        constructorModelo.ApplyConfiguration(new ConfiguracionVentaEstadistica());
    }
}
