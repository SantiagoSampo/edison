using System.Text;
using Edison.Protocolo.Interfaces;

namespace Edison.Protocolo.MensajeSolicitud;

public class Solicitud : Mensaje
{
    private const int MaxLargoRecurso = 26;

    private string _recurso = string.Empty;

    public SolicitudAccion Accion { get; set; }

    public string Recurso
    {
        get => _recurso;
        set
        {
            ValidarRecurso(value);
            _recurso = value;
        }
    }

    public Solicitud(SolicitudAccion accion, string recurso, Datos.Cuerpo? cuerpo = null) : base(cuerpo)
    {
        Recurso = recurso;
        Accion = accion;
    }

    public static async Task<Solicitud> RecibirAsync(ILector lector, CancellationToken ct = default)
    {
        SolicitudAccion accion = (SolicitudAccion)await lector.LeerByteAsync(ct);

        string recurso = await LeerRecursoAsync(lector, ct);

        Solicitud solicitud = new(accion, recurso);
        solicitud.Lector = lector;
        await solicitud.LeerEncabezadosAsync(ct);

        return solicitud;
    }

    private static async Task<string> LeerRecursoAsync(ILector lector, CancellationToken ct)
    {
        byte[] recursoEnBytes = new byte[MaxLargoRecurso];
        await lector.LeerAsync(recursoEnBytes, ct);

        int final = Array.IndexOf(recursoEnBytes, (byte)0);
        int largo = final == -1
            ? recursoEnBytes.Length
            : final;

        return Encoding.ASCII.GetString(recursoEnBytes, 0, largo);
    }

    private void ValidarRecurso(string recurso)
    {
        if (recurso.Length > MaxLargoRecurso || recurso.Any(c => !char.IsAscii(c)))
        {
            throw new ArgumentException(
                $"Recurso debe ser un string de caracteres ASCII de largo menor o igual a {MaxLargoRecurso}.");
        }
    }

    // Escribe [Accion][Recurso][Cant. Encabezados][Largo datos][Encabezados...][Cuerpo...]
    public async Task EnviarAsync(IEscritor escritor, CancellationToken ct = default)
    {
        byte[] recursoEnBytes = new byte[MaxLargoRecurso];
        Encoding.ASCII.TryGetBytes(_recurso, recursoEnBytes, out _);
        await escritor.EscribirByteAsync((byte)Accion, ct);
        await escritor.EscribirAsync(recursoEnBytes, ct);
        await EscribirContenidoAsync(escritor, ct);
    }

    protected override string CabeceraTexto() => $"{Accion:G} {Recurso}";
}
