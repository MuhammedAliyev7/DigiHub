namespace DigiHub.Application.DTOs.Builds;

public class BuildResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublic { get; set; }
    public decimal TotalPrice { get; set; }
    public IReadOnlyCollection<BuildItemResponseDto> Items { get; set; } = Array.Empty<BuildItemResponseDto>();
}
