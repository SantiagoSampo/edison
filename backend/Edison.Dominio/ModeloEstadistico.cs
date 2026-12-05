namespace Edison.Dominio;

public class ModeloEstadistico
{
    private ModeloEstadistico()
    {
    }

    public ModeloEstadistico(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del modelo no puede ser vacío.");
        }

        Nombre = nombre;
    }

    public string Nombre { get; init; } = null!;
    public bool Eliminado { get; set; }
}
