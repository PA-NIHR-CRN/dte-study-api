using BPOR.Domain.Enums;
using BPOR.Rms.VolunteerInformation.Models;
using FluentValidation;
using NIHR.Infrastructure.AspNetCore.Validation;

namespace BPOR.Rms.VolunteerInformation.Validators;

/// <summary>
/// Defines rules that apply to each VIP property at all times.
/// </summary>
public class VsiValidator : AbstractValidator<VsiEditModel>
{
    public VsiValidator()
    {
        RuleFor(i => i.Description)
            .NotEmpty().WithMessage(i => i.StudyKind switch
            {
                StudyTypeKind.Study => "You must enter a description of your study.",
                StudyTypeKind.Opportunity => "You must enter a description of your opportunity.",
                _ => throw new ArgumentOutOfRangeException(nameof(i.StudyKind), i.StudyKind, "Unsupported study type.")
            })
            .MaximumLengthWithStandardMessage(Constants.AboutTheStudyMaxLength);
        RuleFor(i => i.StudyType)
            .NotNull().WithMessage("Select an option to continue");
        RuleFor(i => i.WhatYouWillDo)
            .MaximumLengthWithStandardMessage(Constants.WhatYouWillDoMaxLength)
            .NotNull().WithMessage("Provide a brief description of what the volunteer will be doing as part of the study.");
        RuleFor(i => i.CostReimbursement)
            .NotNull().WithMessage("Select an option to continue");
        RuleFor(i => i.HasIncentive)
            .NotNull().WithMessage("Select an option to continue");
        RuleFor(i => i.IncentiveDetails)
            .MaximumLengthWithStandardMessage(Constants.IncentiveDetailsMaxLength)
            .NotNull().WithMessage("Provide details of the incentive that will be provided to the volunteer.\n")
            .When(i => i.HasIncentive == true);
        RuleFor(i => i.NumberOfVisits)
            .MaximumLengthWithStandardMessage(Constants.NumberOfVisitsMaxLength)
            .NotNull().WithMessage("Provide the number of times a person would need to visit the place of research.");
        RuleFor(i => i.StudyDuration)
            .MaximumLengthWithStandardMessage(Constants.StudyDurationMaxLength)
            .NotNull().WithMessage("Provide details of how long this study is expected to last. This can be days, months, years, or specific dates (if any).");
        RuleFor(i => i.StudyFormat)
            .MaximumLengthWithStandardMessage(Constants.StudyFormatMaxLength)
            .NotNull().WithMessage("Describe the different stages of the study, including treatments and follow-up appointments.");
        RuleFor(i => i.OtherDetails)
            .MaximumLengthWithStandardMessage(Constants.OtherDetailsMaxLength);
        RuleFor(i => i.PreScreenerUrl)
            .Uri();
        RuleFor(i => i.ExternalWebsiteUrl)
            .Uri();
        RuleFor(i => i.InfoToRegisterByEmail)
            .MaximumLengthWithStandardMessage(Constants.InfoToRegisterByEmailMaxLength);
    }
}