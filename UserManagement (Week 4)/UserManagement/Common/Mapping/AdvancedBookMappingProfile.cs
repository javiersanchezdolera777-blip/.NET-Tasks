using AutoMapper;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOs;
using UserManagement.Common.Mapping.Resolvers;

namespace UserManagement.Common.Mapping;

public class AdvancedBookMappingProfile : Profile 
{
    public AdvancedBookMappingProfile()
    {
        // --- MAPEO DE ENTRADA: De Request a Entidad ---
        // Mapeamos 'CreateBookProfileRequest' a 'Book'
        CreateMap<CreateBookProfileRequest, Book>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid())) // Generar ID
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow)) // Fecha creación
            .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.StockQuantity > 0)) // Disponibilidad
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore()) //  Ignorar fecha actualización

            // Task 1.2 (Conditional Mapping)

            // 1) CoverImageUrl (null for children)
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Category == BookCategory.Children
                ? null      // bloqueamos imagen para niños
                : src.CoverImageUrl))  // sí las mostramos para las demás categorías
            
            // 2) 10% de descuento si es un libro para niños
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Category == BookCategory.Children
                ? src.Price * 0.90m // Aplico 10% de descuento para niños
                : src.Price)); // precio normal para otras categorías

        // --- MAPEO DE SALIDA: De Entidad a DTO ---
        //  Mapeamos 'Book' a 'BookProfileDto'; Conectamos los RESOLVERS
        CreateMap<Book, BookProfileDto>()
            .ForMember(dest => dest.CategoryDisplayName, opt => opt.MapFrom<CategoryDisplayResolver>())
            .ForMember(dest => dest.FormattedPrice, opt => opt.MapFrom<PriceFormatterResolver>())
            .ForMember(dest => dest.PublishedAge, opt => opt.MapFrom<PublishedAgeResolver>())
            .ForMember(dest => dest.AuthorInitials, opt => opt.MapFrom<AuthorInitialsResolver>())
            .ForMember(dest => dest.AvailabilityStatus, opt => opt.MapFrom<AvailabilityStatusResolver>());
        
    }
}