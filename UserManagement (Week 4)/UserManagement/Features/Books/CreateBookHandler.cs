using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UserManagement.Features.Books.DTOs;
using UserManagement.Persistence;
using FluentValidation;
using UserManagement.Common.Logging;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Features.Books;

// Usamos constructor primario para inyectar Contexto, Mapper y Logger
public class CreateBookHandler(
    UserManagementContext context,
    IMapper mapper,
    ILogger<CreateBookHandler> logger,
    IValidator<CreateBookProfileRequest> validator)
{
    // Generar un ID corto para la operación 
    private string GenerateOperationId() => Guid.NewGuid().ToString().Substring(0, 8);

    public async Task<IResult> Handle(CreateBookProfileRequest request)
    {
        // Inicialización de Cronómetros y Variables 
        var totalTimer = Stopwatch.StartNew(); // cronómetro
        var operationId = GenerateOperationId(); // llamamos a la función para generar un ID de operación
        bool success = false;
        string? errorReason = null;

        // Inicializar tiempos a cero
        TimeSpan validationDuration = TimeSpan.Zero;
        TimeSpan databaseSaveDuration = TimeSpan.Zero;
        Book book = null!; // Para usar fuera del try

        //  Usar logging scope para toda la operación 
        using (logger.BeginScope(new Dictionary<string, object>
               {
                   ["OperationId"] = operationId,
                   ["BookISBN"] = request.ISBN
               }))
        {
            // Loggear inicio de operación 
            logger.LogInformation(LogEvents.BookCreationStarted,
                "Book creation started for {Title} by {Author} (ISBN: {ISBN}, Category: {Category})",
                request.Title, request.Author, request.ISBN, request.Category);
            
            try
            {
                // 1. Validación de Unicidad (Comprobamos si ya existe un libro con ese ISBN)
                var exists = await context.Books.AnyAsync(b => b.ISBN == request.ISBN);
                if (exists)
                {
                    // Logueamos el warning
                    logger.LogWarning("Fallo al crear libro: El ISBN {ISBN} ya existe.", request.ISBN);
                
                    // Lanzamos excepción para que el Test la detecte (cambio hecho para el módulo 4, antes lo tenía con 'Results.Conflict')
                    // ahora el bloque 'catch' captura el error
                    throw new ValidationException($"Book with ISBN '{request.ISBN}' already exists.");
                }

                // 2. Mapeo y Guardado 
                book = mapper.Map<Book>(request);
                context.Books.Add(book);
                await context.SaveChangesAsync();
            
                success = true;
            }
            catch (Exception ex)
            {
                // Log de error en catch 
                errorReason = ex.GetType().Name;
                logger.LogError(
                    ex,
                    "Error processing book {Title} (ISBN: {ISBN}). Reason: {Reason}",
                    request.Title, request.ISBN, errorReason);

                throw; // Re-throw para el GlobalExceptionHandler 
            }
            finally
            {
                // LOG DE Métricas Final (siempre se ejecuta) 
                totalTimer.Stop();

                if (success || !string.IsNullOrEmpty(errorReason))
                {
                    var finalMetrics = new BookCreationMetrics(
                        OperationId: operationId,
                        BookTitle: request.Title,
                        ISBN: request.ISBN,
                        Category: request.Category,
                        ValidationDuration: validationDuration,
                        DatabaseSaveDuration: databaseSaveDuration,
                        TotalDuration: totalTimer.Elapsed,
                        Success: success,
                        ErrorReason: errorReason
                    );
                    logger.LogBookCreationMetrics(finalMetrics);
                }
            }

            // Devolver respuesta (si no hay excepción)
            return Results.Created($"/books/{book.Id}", mapper.Map<BookProfileDto>(book));
        }
    }

}