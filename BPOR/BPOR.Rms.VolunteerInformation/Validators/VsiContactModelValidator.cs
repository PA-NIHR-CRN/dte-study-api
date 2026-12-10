using BPOR.Rms.VolunteerInformation.Models;
using FluentValidation;

namespace BPOR.Rms.VolunteerInformation.Validators;

public class VsiContactModelValidator : AbstractValidator<VsiContactModel>
{
    public VsiContactModelValidator()
    {
        RuleFor(i => i.PhoneNumber)
            .MaximumLength(32).WithMessage("You can add up to 32 characters")
            .NotNull().WithMessage("You must enter a UK phone number.");
        RuleFor(i => i.Name)
            .MaximumLength(100).WithMessage("You can add up to 100 characters");
        RuleFor(i => i.Organisation)
            .MaximumLength(100).WithMessage("You can add up to 100 characters");
        RuleFor(i => i.Email)
            .EmailAddress();
        RuleFor(i => i.Role)
            .MaximumLength(100).WithMessage("You can add up to 100 characters");
    }
}