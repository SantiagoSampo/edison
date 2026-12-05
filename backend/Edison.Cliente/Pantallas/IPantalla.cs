namespace Edison.Cliente.Pantallas;

public interface IPantalla
{
    Task<IPantalla?> MostrarAsync();
}
