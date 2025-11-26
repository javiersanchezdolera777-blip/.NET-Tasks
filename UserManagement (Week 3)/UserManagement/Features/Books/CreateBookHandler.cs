using UserManagement.Persistence;
// using UserManagement.Validators;  Tampoco lo necesitamos al hacer 'FluentValidation' del 8to10 document
using FluentValidation;

namespace UserManagement.Features.Books;

public class CreateBookHandler(UserManagementContext context, IValidator<CreateBookRequest> validator)
{
    // I already don't need to use these lines (I use the paramters of the main constructor directly in the methods)
    // private readonly UserManagementContext _context = context;
    // private readonly IValidator<CreateBookRequest> _validator = validator;
    
    public async Task<IResult> Handle(CreateBookRequest request)
    {
        // Usa 'validator' (el parámetro del constructor) directamente
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }
        
        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            Year = request.Year
        };
        
        // I use 'context' (the contstructor's parameter) directly
        context.Books.Add(book);
        await context.SaveChangesAsync();

        return Results.Created($"/books/{book.Id}", book);
    }
}