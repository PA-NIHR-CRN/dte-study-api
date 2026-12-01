using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BPOR.Domain.Entities.Configuration;

public class ParticipantContactMethodConfiguration : IEntityTypeConfiguration<ParticipantContactMethod>
{
    public void Configure(EntityTypeBuilder<ParticipantContactMethod> builder)
    {
        builder.HasIndex(p => new { p.ContactMethodId });
        builder.HasIndex(p => new { p.IsDeleted, p.ParticipantId, p.ContactMethodId });
    }
}