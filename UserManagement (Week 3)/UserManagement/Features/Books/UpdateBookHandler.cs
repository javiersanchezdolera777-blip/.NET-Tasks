using UserManagement.Persistence;
// using UserManagement.Validators; Tampoco lo necesitamos al hacer 'FluentValidation' del 8to10 document
using FluentValidation;

namespace UserManagement.Features.Books;

public class UpdateBookHandler(UserManagementContext context, IValidator<UpdateBookRequest> validator)
{
    // I already don't need to use these lines (I use the paramters of the main constructor directly in the methods)
     // private readonly UserManagementContext _context = context;
     // private readonly IValidator<UpdateBookRequest> _validator = validator;
     
    // Recibe el 'id' de la URL y el 'request' del body
    public async Task<IResult> Handle(int id, UpdateBookRequest request)
    {
        // 1- Validamos los datos del body 
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }

        // 2- Buscamos el libro por el 'id' de la URL (igual que en Delete/GetById)
        var book = await context.Books.FindAsync(id);

        if (book is null)
        {
            return Results.NotFound($"Not found the book which ID is {id}");
        }

        // 3- Actualizar las propiedades del libro encontrado
        book.Title = request.Title;
        book.Author = request.Author;
        book.Year = request.Year;

        // 4- Guardar los cambios
        await context.SaveChangesAsync();

        // 5- Devolver el libro actualizado
        return Results.Ok(book);
    }
}