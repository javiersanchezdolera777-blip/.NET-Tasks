using FluentValidation;
using UserManagement.Features.Books;

namespace UserManagement.Validators;

public class CreateBookValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("The title is mandatory.");
        RuleFor(x => x.Author).NotEmpty().WithMessage("You need to write an author.");
        RuleFor(x => x.Year)
            .GreaterThan(0)
            .WithMessage("The year must be a valid number");
    }
    
}