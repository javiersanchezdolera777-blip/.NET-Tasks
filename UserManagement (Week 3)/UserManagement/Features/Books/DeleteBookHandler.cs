using Microsoft.EntityFrameworkCore;
using UserManagement.Persistence;

namespace UserManagement.Features.Books;

public class DeleteBookHandler(UserManagementContext dbContext)
{
    private readonly UserManagementContext _dbContext = dbContext;
    
    public async Task<IResult> Handle(DeleteBookRequest request)
    {
        // Buscamos el libro por su Id. Usar FindAsync es más eficiente.
        var book = await _dbContext.Books.FindAsync(request.Id);

        // Si no se encuentra, devolvemos NotFound
        if (book is null)
        {
            return Results.NotFound($"Not found the book which ID is {request.Id}");
        }

        // Si se encuentra, lo borramos
        _dbContext.Books.Remove(book);
        await _dbContext.SaveChangesAsync();

        // Devolvemos "No Content", que es el estándar para un DELETE exitoso
        return Results.NoContent();
    }
    
}