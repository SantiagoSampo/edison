using Edison.Comun;
using Edison.ServidorDeComprobantes.Config;

namespace Edison.ServidorDeComprobantes.Notificaciones;

public static class FabricaNotificadores
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private static readonly IReadOnlyList<IFormatoWebhook> Formatos =
    [
        new FormatoWebhookGenerico(),
        new FormatoWebhookDiscord()
    ];

    public static INotificadorComprobantes DesdeConfiguracion()
    {
        string url = Configuracion.Leer(ClavesConfig.UrlWebhook, string.Empty);

        if (string.IsNullOrWhiteSpace(url))
        {
            Consola.Info("Webhook de comprobantes desactivado (no se configuró una URL).");
            return new NotificadorDesactivado();
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) || uri.Scheme is not ("http" or "https"))
        {
            throw new InvalidOperationException($"La URL del webhook de comprobantes '{url}' no es válida.");
        }

        string nombreFormato = Configuracion.Leer(ClavesConfig.FormatoWebhook, "generico");
        IFormatoWebhook formato = Formatos.FirstOrDefault(f =>
                                      f.Nombre.Equals(nombreFormato, StringComparison.OrdinalIgnoreCase))
                                  ?? throw new InvalidOperationException(
                                      $"El formato de webhook '{nombreFormato}' no existe. " +
                                      $"Opciones: {string.Join(", ", Formatos.Select(f => f.Nombre))}.");

        Consola.Info($"Webhook de comprobantes activado ({formato.Nombre}): {uri.Host}");
        return new NotificadorWebhook(new HttpClient { Timeout = Timeout }, formato, uri);
    }
}
