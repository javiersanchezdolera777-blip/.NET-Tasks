using AutoMapper;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;

namespace UserManagement.Common.Mapping.Resolvers;

public class AuthorInitialsResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrWhiteSpace(source.Author)) return "?";
        
        var parts = source.Author.Split(' ', StringSplitOptions.RemoveEmptyEntries);
     
        if (parts.Length == 1) return parts[0][0].ToString().ToUpper();
        
        // Primera letra del primero (nombre) + Primera letra del último (apellido)
        return $"{parts[0][0]}{parts[^1][0]}".ToUpper();
    }
}