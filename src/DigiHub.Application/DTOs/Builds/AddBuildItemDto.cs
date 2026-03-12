using DigiHub.Domain.Enums;

namespace DigiHub.Application.DTOs.Builds;

public class AddBuildItemDto
{
    public Guid ProductId { get; set; }
    public ComponentType ComponentType { get; set; }
    public int Quantity { get; set; } = 1;
}
