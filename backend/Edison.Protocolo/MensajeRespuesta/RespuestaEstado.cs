namespace Edison.Protocolo.MensajeRespuesta;

public enum RespuestaEstado
{
    Ok = 0,
    ErrorDelCliente = 1,
    ErrorDelServidor = 2,
    NoEncontrado = 3,
    NoAutorizado = 4,
    SolicitudMala = 5,
    AccionNoPermitida = 6,
    Creado = 7
}
