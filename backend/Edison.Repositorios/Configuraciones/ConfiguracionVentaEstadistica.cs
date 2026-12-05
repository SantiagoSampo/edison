using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionVentaEstadistica : IEntityTypeConfiguration<VentaEstadistica>
{
    public void Configure(EntityTypeBuilder<VentaEstadistica> constructor)
    {
        constructor.HasKey(v => v.IdVenta);
        constructor.Property(v => v.IdVenta).HasMaxLength(64);

        constructor.Property(v => v.IdReserva).HasMaxLength(64);
        constructor.HasIndex(v => v.IdReserva).IsUnique();

        constructor.Property(v => v.Modelo).HasMaxLength(128);
        constructor.HasIndex(v => v.Modelo);
        constructor.HasIndex(v => v.FechaVenta);

        constructor.Property(v => v.Importe).HasPrecision(38, 2);
    }
}
