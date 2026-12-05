using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionModelo : IEntityTypeConfiguration<Modelo>
{
    public void Configure(EntityTypeBuilder<Modelo> constructor)
    {
        constructor.HasKey(m => m.Nombre);

        constructor
            .HasOne(m => m.Imagen)
            .WithOne()
            .HasForeignKey<Modelo>("ImagenId")
            .OnDelete(DeleteBehavior.SetNull);
        constructor.Navigation(m => m.Imagen).AutoInclude();

        constructor
            .HasOne(m => m.Creador)
            .WithMany()
            .HasForeignKey("CreadorId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        constructor.Navigation(m => m.Creador).AutoInclude();
    }
}
