using BPOR.Domain.Entities.RefData;
using BPOR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NIHR.Infrastructure.EntityFrameworkCore.Extensions;

namespace BPOR.Domain.Entities.Configuration;

public class StudyTypeConfiguration : IEntityTypeConfiguration<StudyType>
{
    public void Configure(EntityTypeBuilder<StudyType> builder)
    {
        builder.ConfigureReferenceData<StudyType, StudyTypeKind>();

        builder.HasData(
            new StudyType { Id = StudyTypeKind.Study, Code = "Study", Description = "Study" },
            new StudyType { Id = StudyTypeKind.Opportunity, Code = "Opportunity", Description = "Opportunity" });
    }
}
