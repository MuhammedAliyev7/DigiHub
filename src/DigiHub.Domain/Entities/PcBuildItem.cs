using DigiHub.Domain.Common;
using DigiHub.Domain.Enums;

namespace DigiHub.Domain.Entities;

public class PcBuildItem : AuditableEntity
{
    public Guid PcBuildId { get; set; }
    public PcBuild PcBuild { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public ComponentType ComponentType { get; set; }
    public int Quantity { get; set; } = 1;
}
