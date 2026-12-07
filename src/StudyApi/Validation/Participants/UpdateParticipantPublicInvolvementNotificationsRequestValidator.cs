using FluentValidation;
using StudyApi.Requests.Participants;
namespace StudyApi.Validation.Participants
{
    public class UpdateParticipantPublicInvolvementNotificationsRequestValidator
        : AbstractValidator<UpdateParticipantPublicInvolvementNotificationsRequest>
    {
        public UpdateParticipantPublicInvolvementNotificationsRequestValidator()
        {
            RuleFor(x => x.PublicInvolvementNotifications).NotNull();
        }
    }
}