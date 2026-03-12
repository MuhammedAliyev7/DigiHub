using DigiHub.Domain.Common;

namespace DigiHub.Domain.Entities;

public class ProductReview : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public Guid AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;

    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
