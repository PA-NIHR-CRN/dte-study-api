using BPOR.Domain.Entities.RefData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BPOR.Domain.Entities.Configuration;

public class StudyTypeConfiguration : IEntityTypeConfiguration<StudyType>
{
    public void Configure(EntityTypeBuilder<StudyType> builder)
    {
        builder.ToTable("SysRefStudyType");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Description).HasMaxLength(100).IsRequired();

        builder.HasData(
            new StudyType { Id = 1, Description = "Study" },
            new StudyType { Id = 2, Description = "Opportunity" });
    }
}
