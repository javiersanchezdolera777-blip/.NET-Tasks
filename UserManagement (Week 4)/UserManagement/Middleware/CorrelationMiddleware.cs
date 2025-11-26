namespace UserManagement.Common.Middleware;

public class CorrelationMiddleware(RequestDelegate next)
{
    private const string CorrelationIdHeader = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        // Intentamos leer el ID de la cabecera (si el cliente lo manda) Si no, generamos uno nuevo
        var correlationId = context.Request.Headers.TryGetValue(CorrelationIdHeader, out var value)
            ? value.ToString()
            : Guid.NewGuid().ToString();

        // Lo añadimos al contexto para que el Logger lo vea
        context.Items["CorrelationId"] = correlationId;

        // Lo devolvemos en la cabecera de respuesta
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[CorrelationIdHeader] = correlationId;
            return Task.CompletedTask;
        });

        // pasamos al siguiente middleware (la API)
        using (var scope = context.RequestServices.GetRequiredService<ILogger<CorrelationMiddleware>>()
                   .BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
        {
            await next(context);
        }
    }
}