using DigiHub.Domain.Enums;

namespace DigiHub.Application.DTOs.Builds;

public class BuildItemResponseDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public ComponentType ComponentType { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
