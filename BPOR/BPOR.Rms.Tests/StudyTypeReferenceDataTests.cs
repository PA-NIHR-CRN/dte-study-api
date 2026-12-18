using BPOR.Domain.Entities;
using BPOR.Domain.Entities.RefData;
using BPOR.Domain.Enums;
using BPOR.Domain.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using NIHR.Infrastructure.EntityFrameworkCore;

namespace BPOR.Rms.Tests;

public class StudyTypeReferenceDataTests
{
    [Fact]
    public void StudyTypeUsesReferenceDataConfiguration()
    {
        var options = new DbContextOptionsBuilder<ParticipantDbContext>()
            .UseMySql("Server=localhost;Database=unused;User=unused;Password=unused",
                new MySqlServerVersion(new Version(8, 0, 0)),
                mysql => mysql.UseNetTopologySuite())
            .Options;

        using var context = new ParticipantDbContext(options);
        var entity = context.Model.FindEntityType(typeof(StudyType))!;
        var study = context.Model.FindEntityType(typeof(Study))!;

        Assert.True(typeof(ReferenceData<StudyTypeKind>).IsAssignableFrom(typeof(StudyType)));
        Assert.Equal("SysRefStudyType", entity.GetTableName());
        Assert.Equal(ValueGenerated.OnAdd, entity.FindProperty(nameof(StudyType.Id))!.ValueGenerated);
        Assert.Equal(255, entity.FindProperty(nameof(StudyType.Code))!.GetMaxLength());
        Assert.Equal(100, entity.FindProperty(nameof(StudyType.Description))!.GetMaxLength());
        Assert.False(entity.FindProperty(nameof(StudyType.Description))!.IsNullable);
        Assert.NotNull(entity.FindProperty(nameof(StudyType.IsDeleted)));
        Assert.Equal(StudyTypeKind.Study, study.FindProperty(nameof(Study.StudyTypeId))!.GetDefaultValue());
        Assert.Contains(study.GetForeignKeys(), key => key.PrincipalEntityType == entity &&
            key.Properties.Single().Name == nameof(Study.StudyTypeId));
    }

    [Fact]
    public void MigrationSeedsStudyTypesAsReferenceData()
    {
        var migration = new AddStudyType();
        var seed = Assert.Single(migration.UpOperations.OfType<InsertDataOperation>());

        Assert.Equal("SysRefStudyType", seed.Table);
        Assert.Equal(new[] { "Id", "Code", "Description", "IsDeleted" }, seed.Columns);
        Assert.Equal(1, seed.Values[0, 0]);
        Assert.Equal("Study", seed.Values[0, 1]);
        Assert.Equal("Study", seed.Values[0, 2]);
        Assert.Equal(false, seed.Values[0, 3]);
        Assert.Equal(2, seed.Values[1, 0]);
        Assert.Equal("Opportunity", seed.Values[1, 1]);
        Assert.Equal("Opportunity", seed.Values[1, 2]);
        Assert.Equal(false, seed.Values[1, 3]);
    }
}
