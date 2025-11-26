namespace UserManagement.Features.Books;

public record GetAllBooksRequest(int Page, int PageSize, string? Author, string? SortBy);  // Page y PageSize from 8to10 document, Author y SortBy from 10to12