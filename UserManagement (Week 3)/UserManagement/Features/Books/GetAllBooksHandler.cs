using Microsoft.EntityFrameworkCore;
using UserManagement.Persistence; 

namespace UserManagement.Features.Books;

// Usamos el constructor primario para inyectar el DbContext
public class GetAllBooksHandler(UserManagementContext context)
{
    private readonly UserManagementContext _context = context;

    // El método se llama Handle y recibe nuestra nueva Request
    public async Task<IResult> Handle(GetAllBooksRequest request)
    {
        var query = _context.Books.AsQueryable();  // "prepárate para consultar la tabla de libros"
        
        // FILTERED (10to12 document); aquí los filtra según autor (en el caso de que se introduzca alguno)
        if (!string.IsNullOrWhiteSpace(request.Author))
        {
            query = query.Where(book => book.Author.Contains(request.Author));
        }
        
        // SORTING (10to12)
        query = request.SortBy?.ToLower() switch
        {
            "title" => query.OrderBy(book => book.Title),
            "year" => query.OrderBy(book => book.Year),
            _ => query.OrderBy(book => book.Id)  // por defecto ordenamos por ID, como estaba antes
        };
        
        // 'await' sirve para que el servidor puede manejar miles de peticiones simultáneamente, en lugar de bloquearse esperando a que la base de datos responda a una sola petición
        // Buscamos en _context.Books e implementamos 'Page' y 'PageSize' (8to10 document)
        var books = await query  // aquí había un '_context.Books' (instrucción "dametodo")
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        // Devolvemos el resultado de Minimal API
        return Results.Ok(books);
    }
}