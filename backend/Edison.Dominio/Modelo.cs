namespace Edison.Dominio;

public class Modelo
{
    private double _precio;
    private string _nombre = null!;
    private string _descripcion = null!;
    private uint _stock;
    private DateTime _fechaEntrega;

    public Usuario Creador { get; init; } = null!;

    public string Nombre
    {
        get => _nombre;
        set
        {
            ValidarNombre(value);
            _nombre = value;
        }
    }

    private void ValidarNombre(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new Exception("El nombre del modelo no puede ser vacío.");
        }
    }

    public string Descripcion
    {
        get => _descripcion;
        set
        {
            ValidarDescripcion(value);
            _descripcion = value;
        }
    }

    private void ValidarDescripcion(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new Exception("La descripción del modelo no puede ser vacía.");
        }
    }

    public DateTime FechaEntrega
    {
        get => _fechaEntrega;
        set
        {
            ValidarFechaEntrega(value);
            _fechaEntrega = value;
        }
    }

    private void ValidarFechaEntrega(DateTime value)
    {
        if (value < DateTime.Today)
        {
            throw new Exception("La fecha prometida de entrega no puede ser en el pasado.");
        }
    }

    public uint Stock
    {
        get => _stock;
        set
        {
            ValidarStock(value);
            _stock = value;
        }
    }

    private void ValidarStock(uint value)
    {
        if (value == 0)
        {
            throw new Exception("El stock debe ser mayor a cero.");
        }
    }

    public Imagen? Imagen { get; set; }

    public double Precio
    {
        get => _precio;
        set
        {
            ValidarPrecio(value);
            _precio = value;
        }
    }

    private void ValidarPrecio(double value)
    {
        if (!double.IsFinite(value) || value <= 0)
        {
            throw new Exception("El precio debe ser un número finito mayor a cero.");
        }
    }

    private Modelo()
    {
    }

    public Modelo(Usuario creador,
        string nombre,
        string descripcion,
        double precio,
        DateTime fechaEntrega,
        uint stock,
        Imagen? imagen)
    {
        Creador = creador;
        Nombre = nombre;
        Descripcion = descripcion;
        Precio = precio;
        FechaEntrega = fechaEntrega;
        Stock = stock;
        Imagen = imagen;
    }
}
