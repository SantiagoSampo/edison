using Edison.Dominio;
using Edison.Repositorios.Interfaces;

namespace Edison.Servicios;

public class ServicioSesion(IRepositorioUsuarios repositorioUsuarios)
{
    private readonly IRepositorioUsuarios _repositorioUsuarios = repositorioUsuarios;

    public async Task<Usuario> AutenticarAsync(string nombre, string contra, CancellationToken ct = default)
    {
        Usuario? usuario;
        string contraHash;

        await Candados.Usuarios.WaitAsync(ct);
        try
        {
            usuario = await _repositorioUsuarios.ObtenerAsync(nombre, ct);
            ArgumentNullException.ThrowIfNull(usuario);
            contraHash = usuario.ContraHash;
        }
        finally
        {
            Candados.Usuarios.Release();
        }

        if (!HasherSeguro.Verificar(contra, contraHash))
        {
            throw new ArgumentException("Contraseña inválida.");
        }

        return usuario;
    }
}
