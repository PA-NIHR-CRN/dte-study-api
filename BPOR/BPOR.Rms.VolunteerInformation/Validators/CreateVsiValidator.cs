using FluentValidation;

namespace BPOR.Rms.VolunteerInformation.Validators;

/// <summary>
/// Defines additional rules that only apply in the initial VIP creation flow.
/// </summary>
public class CreateVsiValidator : VsiValidator
{
    public CreateVsiValidator()
    {
        RuleFor(i => i.PreScreenerUrl)
            .NotNull().WithMessage("Enter information to Continue. If this is not relevant to your study, Skip this question");
        RuleFor(i => i.ExternalWebsiteUrl)
            .NotNull().WithMessage("Enter information to Continue. If this is not relevant to your study, Skip this question");
        RuleFor(i => i.InfoToRegisterByEmail)
            .NotNull().WithMessage("Enter information to Continue. If this is not relevant to your study, Skip this question");
    }
}