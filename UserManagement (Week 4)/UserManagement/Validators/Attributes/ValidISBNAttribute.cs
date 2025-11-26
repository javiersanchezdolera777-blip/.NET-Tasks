using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace UserManagement.Validators.Attributes;

// Heredamos de ValidationAttribute e implementamos IClientModelValidator para el frontend
public class ValidISBNAttribute : ValidationAttribute, IClientModelValidator
{
    // Validación en el Servidor (C#)
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string isbn)
        {
            return ValidationResult.Success; // Ignoramos nulos (eso es trabajo de [Required])
        }

        // Limpiar guiones y espacios
        var cleanIsbn = isbn.Replace("-", "").Replace(" ", "");

        // Comprobar formato (10 o 13 dígitos numéricos)
        if ((cleanIsbn.Length == 10 || cleanIsbn.Length == 13) && cleanIsbn.All(char.IsDigit))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? "Formato de ISBN inválido");
    }

    // Validación en el Cliente (HTML data-attributes)
    public void AddValidation(ClientModelValidationContext context)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));

        // Añade atributos HTML 'data-val' para que librerías como jQuery Validate lo entiendan
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-isbn", ErrorMessage ?? "Invalid ISBN format");
    }
}