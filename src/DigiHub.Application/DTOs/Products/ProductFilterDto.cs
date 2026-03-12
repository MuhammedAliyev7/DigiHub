using DigiHub.Domain.Enums;

namespace DigiHub.Application.DTOs.Products;

public class ProductFilterDto
{
    private int _pageNumber = 1;
    private int _pageSize = 10;

    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value is < 1 or > 100 ? 10 : value;
    }

    public string? Search { get; set; }
    public ProductCategoryType? Category { get; set; }
    public ComponentType? ComponentType { get; set; }
    public Guid? BrandId { get; set; }
    public bool DiscountOnly { get; set; }
    public string SortBy { get; set; } = "createdAt";
}
