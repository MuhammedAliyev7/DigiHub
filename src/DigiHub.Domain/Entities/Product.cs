using DigiHub.Domain.Common;
using DigiHub.Domain.Enums;

namespace DigiHub.Domain.Entities;

public class Product : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProductCategoryType Category { get; set; }
    public ComponentType ComponentType { get; set; } = ComponentType.None;

    public Guid BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }

    // Technical fields used by calculators / builder
    public int? PerformanceScore { get; set; }
    public int? WattUsage { get; set; }
    public string? Socket { get; set; }
    public string? RamType { get; set; }
    public string? FormFactor { get; set; }

    public ICollection<Discount> Discounts { get; set; } = new List<Discount>();
    public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    public ICollection<ProductQuestion> Questions { get; set; } = new List<ProductQuestion>();
    public ICollection<PcBuildItem> BuildItems { get; set; } = new List<PcBuildItem>();
}
