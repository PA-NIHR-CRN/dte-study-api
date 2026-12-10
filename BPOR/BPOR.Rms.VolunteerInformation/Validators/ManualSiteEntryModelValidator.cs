using BPOR.Rms.VolunteerInformation.Models;
using FluentValidation;

namespace BPOR.Rms.VolunteerInformation.Validators;

public class ManualSiteEntryModelValidator : AbstractValidator<ManualSiteEntryModel>
{
    public ManualSiteEntryModelValidator()
    {
        RuleFor(i => i.Address.AddressLine1)
            .MaximumLength(100).WithMessage("You can add up to 100 characters")
            .NotNull().WithMessage("Enter an address line one before submitting.");
        RuleFor(i => i.Address.AddressLine2)
            .MaximumLength(100).WithMessage("You can add up to 100 characters");
        RuleFor(i => i.Address.AddressLine3)
            .MaximumLength(100).WithMessage("You can add up to 100 characters");
        RuleFor(i => i.Address.AddressLine4)
            .MaximumLength(100).WithMessage("You can add up to 100 characters")
            .NotNull().WithMessage("Enter town or city before submitting.");
        RuleFor(i => i.Address.AddressLine5)
            .MaximumLength(100).WithMessage("You can add up to 100 characters");
        RuleFor(i => i.Address.Postcode)
            .MaximumLength(8).WithMessage("You can add up to 8 characters")
            .NotNull().WithMessage("Enter an post code before submitting.");
    }
}