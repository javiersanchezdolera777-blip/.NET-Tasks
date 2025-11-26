using AutoMapper;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;

namespace UserManagement.Common.Mapping.Resolvers;

public class AvailabilityStatusResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        if (!source.IsAvailable) return "Out of stock";
        if (source.StockQuantity == 0) return "Unavaliable";
        if (source.StockQuantity == 1) return "Last Copy";
        if (source.StockQuantity <= 5) return "Limited Stock";

        return "In Stock"; // > 5
    }
}