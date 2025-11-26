using UserManagement.Features.Books;

namespace UserManagement.Common.Logging;

public record BookCreationMetrics(

    string OperationId,
    string BookTitle,
    string ISBN, 
    BookCategory Category,
    TimeSpan ValidationDuration,      // TimeSpan luego habrá q ponerlo en ms
    TimeSpan DatabaseSaveDuration,    // Aquí igual
    TimeSpan TotalDuration,           // Aquí igual
    bool Success,
    string? ErrorReason = null
);