using Edison.Dominio;
using Edison.Repositorios.Configuraciones;
using Microsoft.EntityFrameworkCore;

namespace Edison.Repositorios;

public sealed class ContextoBd(DbContextOptions<ContextoBd> opciones) : DbContext(opciones)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Modelo> Modelos => Set<Modelo>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<EntradaAuditoria> Auditoria => Set<EntradaAuditoria>();
    public DbSet<Imagen> Imagenes => Set<Imagen>();
    public DbSet<Venta> Ventas => Set<Venta>();

    protected override void OnModelCreating(ModelBuilder constructorModelo)
    {
        constructorModelo.ApplyConfiguration(new ConfiguracionUsuario());
        constructorModelo.ApplyConfiguration(new ConfiguracionModelo());
        constructorModelo.ApplyConfiguration(new ConfiguracionReserva());
        constructorModelo.ApplyConfiguration(new ConfiguracionEntradaAuditoria());
        constructorModelo.ApplyConfiguration(new ConfiguracionImagen());
        constructorModelo.ApplyConfiguration(new ConfiguracionVenta());
    }
}
