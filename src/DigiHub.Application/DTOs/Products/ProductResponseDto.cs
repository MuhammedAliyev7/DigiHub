using DigiHub.Domain.Enums;

namespace DigiHub.Application.DTOs.Products;

public class ProductResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProductCategoryType Category { get; set; }
    public ComponentType ComponentType { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public int? WattUsage { get; set; }
    public int? PerformanceScore { get; set; }
}
