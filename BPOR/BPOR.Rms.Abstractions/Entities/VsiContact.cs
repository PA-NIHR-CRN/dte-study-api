using BPOR.Rms.Abstractions.Interfaces;

namespace BPOR.Rms.Abstractions.Entities;

public class VsiContact : IId<int>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Role { get; set; }
    public string Organisation { get; set; }
    public string? Email { get; set; }
    public string PhoneNumber { get; set; }
}