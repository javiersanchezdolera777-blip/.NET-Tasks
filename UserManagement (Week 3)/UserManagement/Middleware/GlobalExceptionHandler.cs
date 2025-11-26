using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace UserManagement.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // registramos el error en la consola 
        logger.LogError(exception, "Ha ocurrido un error inesperado: {Message}", exception.Message);

        // Creamos una respuesta de error limpia para el usuario
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Error Interno del Servidor",
            Detail = "Ha ocurrido un error inesperado. Por favor, inténtelo más tarde."
        };

        // Enviamos la respuesta JSON
        httpContext.Response.StatusCode = problemDetails.Status.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        // devolvemos 'true' para indicar que hemos manejado la excepción
        return true;
    }
}