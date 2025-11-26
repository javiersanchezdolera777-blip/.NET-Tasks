using AutoMapper;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;

namespace UserManagement.Common.Mapping.Resolvers;

public class PublishedAgeResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        var days = (DateTime.UtcNow - source.PublishedDate).TotalDays;

        if (days < 30) return "New Release";
        if (days < 365) return $"{Math.Floor(days / 30)} months old";
        if (days < 1825) return $"{Math.Floor(days / 365)} years old";
        
        return "Classic";
        
    }
}