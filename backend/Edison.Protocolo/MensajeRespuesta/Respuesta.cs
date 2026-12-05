
using Edison.Protocolo.Interfaces;

namespace Edison.Protocolo.MensajeRespuesta;

public class Respuesta : Mensaje
{
    public RespuestaEstado Estado { get; set; }

    public Respuesta(RespuestaEstado estado, Datos.Cuerpo? cuerpo = null) : base(cuerpo)
    {
        Estado = estado;
    }

    public static async Task<Respuesta> RecibirAsync(ILector lector, CancellationToken ct = default)
    {
        RespuestaEstado estado = (RespuestaEstado)await lector.LeerByteAsync(ct);

        Respuesta respuesta = new(estado);
        respuesta.Lector = lector;
        await respuesta.LeerEncabezadosAsync(ct);

        return respuesta;
    }

    // Escribe [Estado][Cant. Encabezados][Largo datos][Encabezados...][Cuerpo...]
    public async Task EnviarAsync(IEscritor escritor, CancellationToken ct = default)
    {
        await escritor.EscribirByteAsync((byte)Estado, ct);
        await EscribirContenidoAsync(escritor, ct);
    }

    protected override string CabeceraTexto() => $"{Estado:G}";
}
