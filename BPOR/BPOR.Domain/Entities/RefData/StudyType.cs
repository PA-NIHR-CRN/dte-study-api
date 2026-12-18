using BPOR.Domain.Enums;
using NIHR.Infrastructure.EntityFrameworkCore;

namespace BPOR.Domain.Entities.RefData;

public class StudyType : ReferenceData<StudyTypeKind>
{
    protected override int GetIdAsInt() => (int)Id;
}
