using FluentValidation;
using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Validations;

public class ValidationRequestValidator : AbstractValidator<ValidationRequest>
{
    public ValidationRequestValidator()
    {
        RuleFor(x => x.Bvn)
            .NotEmpty()
            .WithMessage("BVN is required.")
            .Length(11)
            .WithMessage("BVN must be exactly 11 digits.")
            .Matches(@"^\d+$")
            .WithMessage("BVN must contain only numbers.");

        RuleFor(x => x.Nin)
            .NotEmpty()
            .WithMessage("NIN is required.")
            .Length(11)
            .WithMessage("NIN must be exactly 11 digits.")
            .Matches(@"^\d+$")
            .WithMessage("NIN must contain only numbers.");
    }
}
