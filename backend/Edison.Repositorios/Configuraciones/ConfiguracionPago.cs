using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionPago : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> constructor)
    {
        constructor.HasKey(p => p.Id);

        constructor.Property(p => p.IdReserva).HasMaxLength(64);
        constructor.HasIndex(p => p.IdReserva);

        constructor.Property(p => p.Importe).HasPrecision(38, 2);
    }
}
