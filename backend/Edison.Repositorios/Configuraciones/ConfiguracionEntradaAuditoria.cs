using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionEntradaAuditoria
    : IEntityTypeConfiguration<EntradaAuditoria>
{
    public void Configure(EntityTypeBuilder<EntradaAuditoria> constructor)
    {
        constructor.HasOne(e => e.Actor)
            .WithMany()
            .HasForeignKey("ActorId")
            .OnDelete(DeleteBehavior.Restrict);
        constructor.Navigation(e => e.Actor).AutoInclude();

        constructor.HasKey("ActorId", "FechaYHora");
    }
}
