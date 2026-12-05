using System.Globalization;

namespace Edison.Dominio;

public class Imagen
{
    private static readonly HashSet<string> ExtensionesValidas =
    [
        "jpg",
        "jpeg",
        "jpe",
        "png",
        "gif",
        "bmp",
        "webp",
        "tga",
        "tif",
        "tiff",
        "ico",
        "svg",
        "avif",
        "heic",
        "heif",
        "jfif",
        "psd",
        "raw"
    ];

    private readonly string _extension = null!;

    private Imagen()
    {
    }

    public Imagen(string id, string extension)
    {
        Id = id;
        Extension = extension.Trim();
    }

    public string Id { get; } = null!;

    public string Extension
    {
        get => _extension;
        private init
        {
            ValidarExtension(value);
            _extension = value;
        }
    }

    private void ValidarExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension) ||
            !ExtensionesValidas.Contains(extension.ToLower(CultureInfo.InvariantCulture)))
        {
            throw new ArgumentException("La extensión de la imagen no es válida.");
        }
    }
}
