namespace UserManagement.Common.Logging;

public static class LoggingExtensions
{
    // El método de extensión para publicar las métricas
    public static void LogBookCreationMetrics(this ILogger logger, BookCreationMetrics metrics)
    {
        var eventId = metrics.Success ? LogEvents.BookCreationCompleted : LogEvents.BookValidationFailed;
        
        // El mensaje de Log (User-facing/Log system) se escribe en inglés
        logger.LogInformation(
            new EventId(eventId, "BookCreationMetrics"),
            "Book Operation {OperationId}: {Title} (ISBN: {ISBN}, Category: {Category}) - Success: {Success}. " + 
            "Times[ms] -> Total: {Total} | DB: {DB} | Val: {Val}. Error: {Error}",
            metrics.OperationId,
            metrics.BookTitle,
            metrics.ISBN,
            metrics.Category, 
            metrics.Success,
            metrics.TotalDuration.TotalMilliseconds,
            metrics.DatabaseSaveDuration.TotalMilliseconds,
            metrics.ValidationDuration.TotalMilliseconds,
            metrics.ErrorReason ?? "None" // 
        );
    }
}