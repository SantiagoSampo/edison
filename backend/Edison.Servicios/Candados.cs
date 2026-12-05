namespace Edison.Servicios;

public static class Candados
{
    public static readonly SemaphoreSlim Usuarios = new(1, 1);
    public static readonly SemaphoreSlim StockYReservas = new(1, 1);
    public static readonly SemaphoreSlim Auditoria = new(1, 1);
    public static readonly SemaphoreSlim ImagenesModelos = new(1, 1);
    public static readonly SemaphoreSlim Pagos = new(1, 1);
}
