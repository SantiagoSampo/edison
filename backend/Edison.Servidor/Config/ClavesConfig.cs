namespace Edison.Servidor.Config;

public static class ClavesConfig
{
    public const string IpServidor = "EDISON_SERVIDOR_IP_ESCUCHA";
    public const string PuertoServidor = "EDISON_SERVIDOR_PUERTO_TCP";
    public const string CarpetaFotos = "EDISON_SERVIDOR_CARPETA_IMAGENES";
    public const string SegundosParaProcesarReserva = "EDISON_SERVIDOR_SEGUNDOS_PROCESAMIENTO_RESERVA";
    public const string ClientesEnColaMaximo = "EDISON_SERVIDOR_MAX_CLIENTES_EN_COLA";
    public const string CadenaConexionBd = "EDISON_SERVIDOR_CONEXION_BD";
    public const string CarpetaComprobantes = "EDISON_SERVIDOR_CARPETA_COMPROBANTES";
    public const string PuertoGrpc = "EDISON_SERVIDOR_PUERTO_GRPC";
    public const string PuertoWebhook = "EDISON_SERVIDOR_PUERTO_WEBHOOK";
    public const string SecretoWebhookPagos = "EDISON_PAGOS_SECRETO_WEBHOOK";
    public const string UrlGrpcPagos = "EDISON_PAGOS_URL_GRPC";
}
