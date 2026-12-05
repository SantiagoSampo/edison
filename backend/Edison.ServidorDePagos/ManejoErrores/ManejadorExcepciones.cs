using Edison.Servicios.Excepciones;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Edison.ServidorDePagos.ManejoErrores;

public class ManejadorExcepciones(ILogger<ManejadorExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken ct)
    {
        (int estado, string titulo) = excepcion switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "Solicitud inválida"),
            ExcepcionCredencialesInvalidas => (StatusCodes.Status401Unauthorized, "Credenciales inválidas"),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Acceso denegado"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "No encontrado"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Operación no permitida"),
            ExcepcionPrincipalNoDisponible => (StatusCodes.Status503ServiceUnavailable, "Servidor principal no disponible"),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
        };

        if (estado == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(excepcion, "Error inesperado en {Metodo} {Ruta}", contexto.Request.Method, contexto.Request.Path);
        }

        contexto.Response.StatusCode = estado;
        await contexto.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = estado == StatusCodes.Status500InternalServerError ? "Ocurrió un error inesperado." : excepcion.Message,
            Instance = contexto.Request.Path
        }, ct);

        return true;
    }
}
