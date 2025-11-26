using FluentValidation;
using UserManagement.Features.Books;

namespace UserManagement.Validators;

public class UpdateBookValidator : AbstractValidator<UpdateBookRequest>
{
    public UpdateBookValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("The title is mandatory");
        RuleFor(x => x.Author).NotEmpty().WithMessage("You need to write an author.");
        RuleFor(x => x.Year)
            .GreaterThan(0)
            .WithMessage("The year must be a valid number");
    }
    
}