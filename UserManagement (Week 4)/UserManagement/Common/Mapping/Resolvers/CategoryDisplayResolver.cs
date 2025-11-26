using AutoMapper;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;

namespace UserManagement.Common.Mapping.Resolvers;

public class CategoryDisplayResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        return source.Category switch
        {
            BookCategory.Fiction => "Fiction & Literature",
            BookCategory.NonFiction => "Non-Fiction",
            BookCategory.Technical => "Technical & Professional",
            BookCategory.Children => "Children's Books",
            _ => "Uncategorized"
        };
    }
}