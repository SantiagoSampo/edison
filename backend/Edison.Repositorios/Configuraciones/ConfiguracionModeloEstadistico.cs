using Edison.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Edison.Repositorios.Configuraciones;

public class ConfiguracionModeloEstadistico : IEntityTypeConfiguration<ModeloEstadistico>
{
    public void Configure(EntityTypeBuilder<ModeloEstadistico> constructor)
    {
        constructor.HasKey(m => m.Nombre);
        constructor.Property(m => m.Nombre).HasMaxLength(128);
    }
}
