using Edison.Dominio;
using Edison.Repositorios.Interfaces;

namespace Edison.Servicios;

public class ServicioUsuarios(IRepositorioUsuarios repositorioUsuarios)
{
    private readonly IRepositorioUsuarios _repositorioUsuarios = repositorioUsuarios;

    public async Task RegistrarUsuarioAsync(string nombre, string contra, CancellationToken ct = default)
    {
        ValidarContraDeUsuario(contra);
        string contraHash = HasherSeguro.Hash(contra);

        await Candados.Usuarios.WaitAsync(ct);
        try
        {
            if (await _repositorioUsuarios.ExisteAsync(nombre, ct))
            {
                throw new ArgumentException("El nombre de usuario ya existe.");
            }

            Usuario usuario = new(nombre, contraHash);

            await _repositorioUsuarios.AgregarAsync(usuario, ct);
        }
        finally
        {
            Candados.Usuarios.Release();
        }
    }

    private static void ValidarContraDeUsuario(string contra)
    {
        ArgumentNullException.ThrowIfNull(contra);

        if (contra.Length < 8)
        {
            throw new ArgumentException(
                "La contraseña debe tener por lo menos 8 caracteres.",
                nameof(contra));
        }

        bool contieneMayuscula = false;
        bool contieneMinuscula = false;
        bool contieneDigito = false;
        bool contieneSimbolo = false;

        foreach (char c in contra)
        {
            contieneMayuscula |= char.IsUpper(c);
            contieneMinuscula |= char.IsLower(c);
            contieneDigito |= char.IsDigit(c);

            contieneSimbolo |= !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c);

            if (contieneMayuscula &&
                contieneMinuscula &&
                contieneDigito &&
                contieneSimbolo)
            {
                return;
            }
        }

        if (!contieneMayuscula)
        {
            throw new ArgumentException(
                "La contraseña debe contener al menos una letra mayúscula.",
                nameof(contra));
        }

        if (!contieneMinuscula)
        {
            throw new ArgumentException(
                "La contraseña debe contener al menos una letra minúscula.",
                nameof(contra));
        }

        if (!contieneDigito)
        {
            throw new ArgumentException(
                "La contraseña debe contener al menos un dígito.",
                nameof(contra));
        }

        if (!contieneSimbolo)
        {
            throw new ArgumentException(
                "La contraseña debe contener al menos un símbolo.",
                nameof(contra));
        }
    }
}
