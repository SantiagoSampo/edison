using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionReservaEstadistica : IEntityTypeConfiguration<ReservaEstadistica>
{
    public void Configure(EntityTypeBuilder<ReservaEstadistica> constructor)
    {
        constructor.HasKey(r => r.IdReserva);
        constructor.Property(r => r.IdReserva).HasMaxLength(64);

        constructor.Property(r => r.Modelo).HasMaxLength(128);
        constructor.HasIndex(r => r.Modelo);

        constructor.Property(r => r.Importe).HasPrecision(38, 2);
    }
}
