using AutoMapper;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;

namespace UserManagement.Common.Mapping.Resolvers;

public class PriceFormatterResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        return source.Price.ToString("C2"); // C2 es el formato estándar para Moneda (Currency) con 2 decimales
    }
}