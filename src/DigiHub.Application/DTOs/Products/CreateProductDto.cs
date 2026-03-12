using DigiHub.Domain.Enums;

namespace DigiHub.Application.DTOs.Products;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProductCategoryType Category { get; set; }
    public ComponentType ComponentType { get; set; }
    public Guid BrandId { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public int? PerformanceScore { get; set; }
    public int? WattUsage { get; set; }
    public string? Socket { get; set; }
    public string? RamType { get; set; }
    public string? FormFactor { get; set; }
}
