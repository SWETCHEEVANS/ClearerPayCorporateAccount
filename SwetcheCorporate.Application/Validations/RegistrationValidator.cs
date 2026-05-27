using FluentValidation;
using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Validations;

public class RegistrationValidator : AbstractValidator<RegistrationRequestDto>
{
    public RegistrationValidator()
    {
        // 1. Personal Info
        RuleFor(x => x.BusinessOwnerInfo.Firstname).NotEmpty().MinimumLength(3);
        RuleFor(x => x.BusinessOwnerInfo.Lastname).NotEmpty().MinimumLength(3);
        RuleFor(x => x.BusinessOwnerInfo.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.BusinessOwnerInfo.Password).NotEmpty().MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long.");

        // 2. Phone Number (Nigerian Format)
        RuleFor(x => x.BusinessOwnerInfo.PhoneNumber)
            .NotEmpty()
            .Matches(@"^(\+234|0)[789][01]\d{8}$")
            .WithMessage("Invalid Nigerian phone number format.");

        // 3. BVN & NIN (Must be exactly 11 digits)
        RuleFor(x => x.BusinessOwnerInfo.BVN)
            .NotEmpty()
            .Length(11)
            .Matches(@"^\d{11}$").WithMessage("BVN must be exactly 11 digits.");

        RuleFor(x => x.BusinessOwnerInfo.NIN)
            .NotEmpty()
            .Length(11)
            .Matches(@"^\d{11}$").WithMessage("NIN must be exactly 11 digits.");

        // 4. Business Info
        RuleFor(x => x.businessInfo.BusinessName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.businessInfo.RegistrationNumber)
            .NotEmpty()
            .Matches(@"^(RC|BN|IT)\d+$")
            .WithMessage("RC Number must start with RC, BN, or IT followed by digits.");
    }
}