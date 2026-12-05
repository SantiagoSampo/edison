using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionReserva : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> constructor)
    {
        constructor.HasKey(r => r.Id);

        constructor.HasOne(r => r.Reservante)
            .WithMany()
            .HasForeignKey("ReservanteId")
            .OnDelete(DeleteBehavior.Restrict);
        constructor.Navigation(r => r.Reservante).AutoInclude();

        constructor.HasOne(r => r.Reservado)
            .WithMany()
            .HasForeignKey("ReservadoId")
            .OnDelete(DeleteBehavior.Restrict);
        constructor.Navigation(r => r.Reservado).AutoInclude();
        constructor.Property(r => r.PrecioUnitario).HasPrecision(38, 2);
    }
}
