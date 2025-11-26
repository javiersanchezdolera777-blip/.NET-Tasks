using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;
using UserManagement.Persistence;
using System.Text.RegularExpressions; // Necesario para Regex

namespace UserManagement.Validators;

public class CreateBookProfileValidator : AbstractValidator<CreateBookProfileRequest>
{
    private readonly UserManagementContext _context;
    private readonly ILogger<CreateBookProfileValidator> _logger;

    public CreateBookProfileValidator(UserManagementContext context, ILogger<CreateBookProfileValidator> logger)
    {
        _context = context;
        _logger = logger;

        // --- REGLAS BÁSICAS Y FORMATO (añadido después) ---

        // 1. Title 
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .Length(1, 200).WithMessage("The title must have between 1 and 200 characters")
            // Falta validación de contenido inapropiado y unicidad (async database check)
            .Must(BeValidTitle).WithMessage("The title contains inappropiate content")
            .MustAsync(BeUniqueTitle).WithMessage("A book with this title and author already exists."); 
            

        // 2. Author 
        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Author is required")
            .Length(2, 100).WithMessage("The author must have  between 2 and 100 characters")
            // Falta regex de caracteres válidos
            .Must(BeValidAuthorName).WithMessage("Author name contains invalid characters."); 

        // 3. ISBN 
        RuleFor(x => x.ISBN)
            .NotEmpty().WithMessage("ISBN is required")
            // Falta formato y unicidad (async)
            .Must(BeValidISBN).WithMessage("Invalid ISBN format.") 
            .MustAsync(BeUniqueISBN).WithMessage("ISBN already exists in the system."); 

        // 4. Category 
        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid category");

        // 5. Price
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("The price must be greater than 0")
            .LessThan(10000).WithMessage("The price must be less than 10000");

        // 6. PublishedDate 
        RuleFor(x => x.PublishedDate)
            .LessThan(DateTime.UtcNow.AddDays(1)).WithMessage("The date cannot be future") // Margen pequeño
            .Must(date => date.Year >= 1400).WithMessage("The date cannot be earlier than 1400");

        // 7. StockQuantity
        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("The stock cannot be negative")
            .LessThanOrEqualTo(100000).WithMessage("The stock cannot exceed 100,000");

        // 8. CoverImageUrl 
        RuleFor(x => x.CoverImageUrl)
            .Must(BeValidImageUrl).When(x => !string.IsNullOrEmpty(x.CoverImageUrl))
            .WithMessage("Invalid image URL");
        
        // -- REGLAS CONDICIONALES (Task 3.3) --

        // Reglas para libros TÉCNICOS
        When(x => x.Category == BookCategory.Technical, () =>
        {
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(20).WithMessage("Technical books must cost at least $20.00");

            RuleFor(x => x.Title)
                .Must(ContainTechnicalKeywords).WithMessage("Technical book title must contain keywords (C#, .NET, Clean, etc.)");

            // Validación Cross-Field: Libros técnicos deben ser recientes (< 5 años)
            RuleFor(x => x.PublishedDate)
                .Must(date => date >= DateTime.UtcNow.AddYears(-5))
                .WithMessage("Technical books must be published within the last 5 years.");
        });

        // Reglas para libros INFANTILES (Children)
        When(x => x.Category == BookCategory.Children, () =>
        {
            RuleFor(x => x.Price)
                .LessThanOrEqualTo(50).WithMessage("Children's books cannot cost more than $50.00");

            RuleFor(x => x.Title)
                .Must(BeAppropriateForChildren).WithMessage("Title contains words inappropriate for children");
        });

        // Reglas para FICCIÓN
        When(x => x.Category == BookCategory.Fiction, () =>
        {
            RuleFor(x => x.Author)
                .MinimumLength(5).WithMessage("Fiction authors must have at least 5 characters in their name.");
        });

        // Reglas Cross-Field generales (libros caros)
        RuleFor(x => x.StockQuantity)
            .LessThanOrEqualTo(20)
            .When(x => x.Price > 100)
            .WithMessage("Expensive books (>$100) cannot have more than 20 units in stock.");

        // 9. Reglas de negocio complejas
        RuleFor(x => x)
            .MustAsync(PassBusinessRules)
            .WithMessage("Business validation failed (check logs for details).");
    }

    // -- MÉTODOS AUXILIARES --

    // Task 3.3 Helper: Palabras técnicas
    private bool ContainTechnicalKeywords(string title)
    {
        var techWords = new[] { "C#", ".NET", "Java", "Python", "Code", "Programming", "Software", "Architecture", "Clean", "Pattern" };
        return techWords.Any(w => title.Contains(w, StringComparison.OrdinalIgnoreCase));
    }

    // Task 3.3 Helper: Apropiado para niños
    private bool BeAppropriateForChildren(string title)
    {
        var badWords = new[] { "Violence", "Horror", "Kill", "Murder", "Death", "Blood" };
        return !badWords.Any(w => title.Contains(w, StringComparison.OrdinalIgnoreCase));
    }

    private bool BeValidImageUrl(string? url)
    {
        if (string.IsNullOrEmpty(url)) return true;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uriResult)) return false;
        if (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps) return false;
        
        var extension = Path.GetExtension(uriResult.LocalPath).ToLower();
        return extension is ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp";
    }
    
    // Checkear palabras inapropiadas en el título
    private bool BeValidTitle(string title)
    {
        var inappropriateWords = new[] { "Spam", "Scam", "Offensive" }; 
        return !inappropriateWords.Any(w => title.Contains(w, StringComparison.OrdinalIgnoreCase));
    }
    
    // Valida que no exista Título + Autor
    private async Task<bool> BeUniqueTitle(CreateBookProfileRequest model, string title, CancellationToken token)
    {
        // nota: FluentValidation permite pasar el modelo entero o solo la propiedad
        return !await _context.Books.AnyAsync(b => b.Title == title && b.Author == model.Author, token);
    }

    // Valida ISBN único
    private async Task<bool> BeUniqueISBN(string isbn, CancellationToken token)
    {
        return !await _context.Books.AnyAsync(b => b.ISBN == isbn, token);
    }

    // Validamos caracteres del autor (letras, espacios, guiones, puntos, apóstrofes)
    private bool BeValidAuthorName(string author)
    {
        return Regex.IsMatch(author, @"^[a-zA-Z\s\-\.\']+$");
    }

    // Validamos formato ISBN (10 o 13 dígitos, permite guiones y espacios)
    private bool BeValidISBN(string isbn)
    {
        var cleanIsbn = isbn.Replace("-", "").Replace(" ", "");
        return cleanIsbn.Length is 10 or 13 && cleanIsbn.All(char.IsDigit);
    }
    
    // - REGLAS DE NEGOCIO COMPLEJAS - (he movido las rules 2, 3 y 4 más arriba para que esté cada una en su bloque)
    private async Task<bool> PassBusinessRules(CreateBookProfileRequest model, CancellationToken token)
    {
        // Rule 1: Daily limit check (max 500 per day)
        var todayCount = await _context.Books.CountAsync(b => b.CreatedAt.Date == DateTime.UtcNow.Date, token);
        if (todayCount >= 500)
        {
            _logger.LogWarning("Business Rule Failed: Daily limit reached");
            return false;
        }


        return true;
    }
}