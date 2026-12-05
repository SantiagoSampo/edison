using Edison.Comun;

namespace Edison.Mensajeria;

public sealed record OpcionesRabbit(string Host, int Puerto, string Usuario, string Contra)
{
    public const string ClaveHost = "EDISON_RABBITMQ_HOST";
    public const string ClavePuerto = "EDISON_RABBITMQ_PUERTO";
    public const string ClaveUsuario = "EDISON_RABBITMQ_USUARIO";
    public const string ClaveContra = "EDISON_RABBITMQ_CONTRASENA";

    public static OpcionesRabbit DesdeConfiguracion() => new(
        Configuracion.Leer(ClaveHost, "localhost"),
        Configuracion.LeerInt(ClavePuerto, 5672),
        Configuracion.Leer(ClaveUsuario, "edison"),
        Configuracion.Leer(ClaveContra, "Edison.2026"));
}
