using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionVenta : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> constructor)
    {
        constructor.HasKey(v => v.Id);

        constructor.Property(v => v.IdPago).IsRequired().HasMaxLength(64);
        constructor.HasIndex(v => v.IdPago).IsUnique();

        constructor.Property(v => v.ModeloNombre).IsRequired().HasMaxLength(255);
        constructor.Property(v => v.Importe).HasPrecision(38, 2);

        constructor.HasOne(v => v.Reserva)
            .WithOne()
            .HasForeignKey<Venta>("ReservaId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        constructor.Navigation(v => v.Reserva).AutoInclude();
    }
}
