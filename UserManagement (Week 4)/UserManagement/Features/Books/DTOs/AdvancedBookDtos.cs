namespace UserManagement.Features.Books.DTOs;

// este es el objeto que usamos para CREAR un libro
// no tiene Id, ni CreatedAt, porque se generan solos

public record CreateBookProfileRequest
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public BookCategory Category { get; set; }
    public decimal Price { get; set; }
    public DateTime PublishedDate { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public int StockQuantity { get; set; } = 1;
}

    // este es el objeto que DEVOLVEMOS al cliente
    // con todas las propiedades "calculadas"
public record BookProfileDto
{
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string CategoryDisplayName { get; set; } // mapped
        public decimal Price { get; set; }
        public string FormattedPrice { get; set; } // mapped
        public DateTime PublishedDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CoverImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public int StockQuantity { get; set; }
        public string PublishedAge { get; set; } // mapped
        public string AuthorInitials { get; set; } // mapped
        public string AvailabilityStatus { get; set; } // mapped
}

