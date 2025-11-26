using System.ComponentModel.DataAnnotations;

namespace UserManagement.Validators.Attributes;

public class PriceRangeAttribute : ValidationAttribute
{
    private readonly decimal _min;
    private readonly decimal _max;

    // Recibimos 'double' porque 'decimal' no se permite en parámetros de atributos
    public PriceRangeAttribute(double min, double max)
    {
        _min = (decimal)min;
        _max = (decimal)max;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;

        if (decimal.TryParse(value.ToString(), out decimal price))
        {
            if (price >= _min && price <= _max)
            {
                return ValidationResult.Success;
            }
        }

        return new ValidationResult(
            ErrorMessage ?? $"El precio debe estar entre {_min:C2} y {_max:C2}");
    }
}