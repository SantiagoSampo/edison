using Edison.Comun;

namespace Edison.ServidorDeComprobantes.Config;

public sealed record OpcionesComprobantes(string Carpeta, TimeSpan DemoraGeneracion)
{
    public static OpcionesComprobantes DesdeConfiguracion() => new(
        Path.GetFullPath(Configuracion.Leer(ClavesConfig.CarpetaComprobantes, "./comprobantes-ventas")),
        TimeSpan.FromSeconds(Configuracion.LeerInt(ClavesConfig.SegundosGeneracion, 5)));
}
