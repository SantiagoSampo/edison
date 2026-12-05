namespace Edison.Cliente;

public class ContextoAplicacion(ClienteEdison cliente, string? directorioDescargas = null)
{
    public ClienteEdison Cliente { get; } = cliente;
    public string Usuario => Cliente.Usuario;
    public bool SesionIniciada => Cliente.SesionIniciada;
    public string DirectorioDescargas { get; set; } = directorioDescargas ?? Environment.CurrentDirectory;

    public async Task IniciarSesionAsync(string usuario, string contra)
    {
        await Cliente.IniciarSesionAsync(usuario, contra);
    }

    public void CerrarSesion()
    {
        Cliente.CerrarSesion();
    }
}
