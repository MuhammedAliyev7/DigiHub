using DigiHub.Domain.Common;

namespace DigiHub.Domain.Entities;

public class PcBuild : AuditableEntity
{
    public Guid AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal TotalPrice { get; set; }
    public bool IsPublic { get; set; }

    public ICollection<PcBuildItem> Items { get; set; } = new List<PcBuildItem>();
}
