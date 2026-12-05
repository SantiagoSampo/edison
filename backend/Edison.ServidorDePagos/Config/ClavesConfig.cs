namespace Edison.ServidorDePagos.Config;

public static class ClavesConfig
{
    public const string PuertoPagos = "EDISON_PAGOS_PUERTO_HTTP";
    public const string CadenaConexionPagos = "EDISON_PAGOS_CONEXION_BD";
    public const string DireccionGrpcPrincipal = "EDISON_SERVIDOR_URL_GRPC";
    public const string ClaveJwt = "EDISON_PAGOS_CLAVE_JWT";
    public const string UrlWebhookPrincipal = "EDISON_SERVIDOR_URL_WEBHOOK_PAGOS";
    public const string SecretoWebhookPagos = "EDISON_PAGOS_SECRETO_WEBHOOK";
    public const string NotificarPagos = "EDISON_PAGOS_NOTIFICAR";
    public const string SegundosReintentoNotificacion = "EDISON_PAGOS_SEGUNDOS_REINTENTO_NOTIFICACION";
    public const string ResultadoSimulacionPagos = "EDISON_PAGOS_RESULTADO_SIMULACION";
    public const string SegundosProcesamientoPago = "EDISON_PAGOS_SEGUNDOS_PROCESAMIENTO";
    public const string PuertoGrpcPagos = "EDISON_PAGOS_PUERTO_GRPC";
}
