using BPOR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NIHR.Infrastructure.EntityFrameworkCore.Extensions;

namespace BPOR.Domain.Entities.Configuration;

public class StudyConfiguration : IEntityTypeConfiguration<Study>
{
    public const int InclusionCriteriaMaxLength = 500;
    public const int DescriptionMaxLength = 250;
    
    public void Configure(EntityTypeBuilder<Study> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.FullName).Name();
        builder.Property(s => s.StudyName).Name();

        builder.Property(s => s.EmailAddress).Email();
        builder.Property(s => s.ChiefInvestigatorEmail).Email();

        builder.Property(s => s.InformationUrl).Url();
        builder.Property(s => s.PreScreenerUrl).Url();
        
        builder.Property(s => s.InclusionCriteria).HasMaxLength(InclusionCriteriaMaxLength);
        builder.Property(s => s.Description).HasMaxLength(DescriptionMaxLength);

        builder.Property(s => s.HasEthicsApproval).HasConversion<bool?>(
                v => v == EthicsApproval.Yes ? true : v == EthicsApproval.NoButApplied ? false : null,
                v => v == true ? EthicsApproval.Yes : v == false ? EthicsApproval.NoButApplied : null);
        
        builder.HasOne(x => x.NihrFundingStatus)
            .WithMany()
            .HasForeignKey(x => x.HasNihrFunding)
            .HasPrincipalKey(x => x.Id);

        builder.Property(x => x.StudyTypeId).HasDefaultValue(StudyTypeKind.Study);

        builder.HasOne(x => x.StudyType)
            .WithMany()
            .HasForeignKey(x => x.StudyTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}