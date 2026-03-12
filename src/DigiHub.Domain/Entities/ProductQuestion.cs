using DigiHub.Domain.Common;

namespace DigiHub.Domain.Entities;

public class ProductQuestion : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public Guid AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;

    public string QuestionText { get; set; } = string.Empty;

    public ICollection<ProductAnswer> Answers { get; set; } = new List<ProductAnswer>();
}
