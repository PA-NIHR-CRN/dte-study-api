using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BPOR.Domain.Entities.Configuration;

public class ParticipantContactMethodConfiguration : IEntityTypeConfiguration<ParticipantContactMethod>
{
    public void Configure(EntityTypeBuilder<ParticipantContactMethod> builder)
    {
        builder.HasIndex(p => new { p.ContactMethodId })
            .HasDatabaseName("IX_ParticipantContactMethod_ContactMethodId");
        builder.HasIndex(p => new { p.ContactMethodId, p.IsDeleted, p.ParticipantId })
            .HasDatabaseName("IX_ParticipantContactMethod_Method_Deleted_Participant");
    }
}