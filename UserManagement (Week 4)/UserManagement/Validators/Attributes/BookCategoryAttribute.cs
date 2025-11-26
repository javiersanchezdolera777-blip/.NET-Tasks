using System.ComponentModel.DataAnnotations;
using UserManagement.Features.Books;

namespace UserManagement.Validators.Attributes;

public class BookCategoryAttribute : ValidationAttribute
{
    private readonly BookCategory[] _allowedCategories;

    public BookCategoryAttribute(params BookCategory[] allowedCategories)
    {
        _allowedCategories = allowedCategories;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not BookCategory category)
        {
            return ValidationResult.Success;
        }

        if (_allowedCategories.Contains(category))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            ErrorMessage ?? $"Categoría no válida. Permitidas: {string.Join(", ", _allowedCategories)}");
    }
}