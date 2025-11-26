using Microsoft.EntityFrameworkCore;
using UserManagement.Persistence;

namespace UserManagement.Features.Books;

public class GetBookByIdHandler(UserManagementContext context)
{
    private readonly UserManagementContext _context = context;

    // El método se llama Handle y recibe nuestra nueva Request
    public async Task<IResult> Handle(GetBookByIdRequest request)
    {
        // Buscamos en _context.Books
        var book = await _context.Books.FindAsync(request.Id);

        if (book is null)
        {
            return Results.NotFound($"Not found the book which ID is {request.Id}");
        }

        // Devolvemos el resultado de Minimal API
        return Results.Ok(book);
    }
}