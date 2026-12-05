namespace Edison.TransferenciaDeDatos.Modelos;

public sealed record RespuestaLoginDto(string Token, string Usuario, DateTime Expira);
