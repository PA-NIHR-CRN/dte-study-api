using BPOR.Rms.VolunteerInformation.Models;
using FluentValidation;

namespace BPOR.Rms.VolunteerInformation.Validators;

/// <summary>
/// Defines rules that apply to the whole VIP and needs to be evaluated only when the VIP is active or becoming active.
/// </summary>
public class VsiContactMethodValidator : AbstractValidator<VsiEditModel>
{
    public VsiContactMethodValidator()
    {
        RuleFor(i => i)
            .Must(i => i.Contacts.Any() || !string.IsNullOrWhiteSpace(i.PreScreenerUrl) ||
                       !string.IsNullOrWhiteSpace(i.ExternalWebsiteUrl))
            .WithMessage(
                "You must provide at least one contact method for the volunteer to get in touch with the study team.");
    }
}