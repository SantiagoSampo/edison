namespace Edison.Dominio;

public class Usuario
{
    private string _nombre = null!;
    public string Nombre
    {
        get => _nombre;
        set
        {
            ValidarNombreDeUsuario(value);
            _nombre = value;
        }
    }
    public string ContraHash { get; set; } = null!;

    private Usuario()
    {
    }

    public Usuario(string nombre, string contraHash)
    {
        Nombre = nombre;
        ContraHash = contraHash;
    }

    private static void ValidarNombreDeUsuario(string nombre)
    {
        if (nombre.Length < 3)
        {
            throw new ArgumentException("El nombre de usuario debe contener al menos 3 caracteres.");
        }

        if (nombre.Any(c => !(char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '.')))
        {
            throw new ArgumentException("El nombre de usuario solo puede contener letras, números, punto o guíon.");
        }
    }
}
