using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using UserManagement.Common.Logging;
using UserManagement.Common.Mapping;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;
using UserManagement.Persistence;
using UserManagement.Validators;
using Xunit;

namespace UserManagement.Tests;

public class CreateBookHandlerIntegrationTests : IDisposable
{
    private readonly UserManagementContext _context;
    private readonly IMapper _mapper;
    private readonly Mock<ILogger<CreateBookHandler>> _loggerMock;
    private readonly Mock<ILogger<CreateBookProfileValidator>> _validatorLoggerMock;
    private readonly CreateBookHandler _handler;

    public CreateBookHandlerIntegrationTests()
    {
        // 1) Configurar Base de Datos en Memoria 
        var options = new DbContextOptionsBuilder<UserManagementContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new UserManagementContext(options);

        // 2) Configurar AutoMapper con nuestros perfiles 
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<AdvancedBookMappingProfile>();
        });
        _mapper = config.CreateMapper();

        // 3) Configurar Mocks de Logger 
        _loggerMock = new Mock<ILogger<CreateBookHandler>>();
        _validatorLoggerMock = new Mock<ILogger<CreateBookProfileValidator>>();

        // 4) Configurar Validador Real (con dependencias)
        var validator = new CreateBookProfileValidator(_context, _validatorLoggerMock.Object);

        // 5) Creamos la instancia del Handler 
        _handler = new CreateBookHandler(_context, _mapper, _loggerMock.Object, validator);
    }

    // hacemos la Limpieza después de cada test 
    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    // - TEST 1: Libro Técnico Válido --
    [Fact]
    public async Task Handle_ValidTechnicalBookRequest_CreatesBookWithCorrectMappings()
    {
        // Arrange
        var request = new CreateBookProfileRequest
        {
            Title = "Advanced C# Patterns", // Tiene keywords técnicos
            Author = "John Doe",
            ISBN = "978-3-16-148410-0",
            Category = BookCategory.Technical,
            Price = 50.00m,
            PublishedDate = DateTime.UtcNow.AddYears(-1), // Reciente (< 5 años)
            StockQuantity = 10
        };

        // Act
        var result = await _handler.Handle(request);

        // Assert
        var createdResult = Assert.IsType<Microsoft.AspNetCore.Http.HttpResults.Created<BookProfileDto>>(result);
        var dto = createdResult.Value;

        Assert.NotNull(dto);
        Assert.Equal("Technical & Professional", dto.CategoryDisplayName); // Resolver Category
        Assert.Equal("50,00 €", dto.FormattedPrice); // Resolver Price
        Assert.Equal("JD", dto.AuthorInitials); // Resolver Initials
        Assert.Equal("In Stock", dto.AvailabilityStatus); // Resolver Status
        
        // Verificar Log de Inicio 
        VerifyLog(LogEvents.BookCreationStarted);
    }

    // - TEST 2: ISBN Duplicado -
    [Fact]
    public async Task Handle_DuplicateISBN_ThrowsValidationExceptionWithLogging()
    {
        // Arrange: Crear un libro existente
        var existingBook = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Original Book",
            Author = "Jane Doe",
            ISBN = "123-4567890123",
            Category = BookCategory.Fiction
        };
        _context.Books.Add(existingBook);
        await _context.SaveChangesAsync();

        // Request con el MISMO ISBN
        var request = new CreateBookProfileRequest
        {
            Title = "Copycat Book",
            Author = "John Smith",
            ISBN = "123-4567890123", // Duplicado
            Category = BookCategory.Fiction,
            Price = 20,
            PublishedDate = DateTime.UtcNow,
            StockQuantity = 5
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(request));
        
        Assert.Contains("already exists", exception.Message); 

        // Verificar Log de Fallo 
        VerifyLog(LogEvents.BookValidationFailed, LogLevel.Warning);
    }

    // - TEST 3: Libro Infantil (Descuento y Mapeo Condicional) -
    [Fact]
    public async Task Handle_ChildrensBookRequest_AppliesDiscountAndConditionalMapping()
    {
        // Arrange
        var request = new CreateBookProfileRequest
        {
            Title = "Happy Bunny", // Título apropiado
            Author = "Beatrix Potter",
            ISBN = "978-0-7232-4770-8",
            Category = BookCategory.Children,
            Price = 20.00m, // Precio base
            CoverImageUrl = "http://malicious-site.com/image.jpg", // Debería filtrarse
            PublishedDate = DateTime.UtcNow,
            StockQuantity = 5
        };

        // Act
        var result = await _handler.Handle(request);

        // Assert
        var createdResult = Assert.IsType<Microsoft.AspNetCore.Http.HttpResults.Created<BookProfileDto>>(result);
        var dto = createdResult.Value;

        Assert.NotNull(dto);
        Assert.Equal("Children's Books", dto.CategoryDisplayName); // Resolver
        Assert.Equal(18.00m, dto.Price); // 20 * 0.9 = 18 (si el descuento se aplica correctamente) 
        Assert.Null(dto.CoverImageUrl); // Imagen filtrada (null) 
    }

    // Helper para verificar logs
    private void VerifyLog(int eventId, LogLevel level = LogLevel.Information)
    {
        _loggerMock.Verify(
            x => x.Log(
                level,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception?, string>>((v, t) => true)),
            Times.AtLeastOnce);
    }
}