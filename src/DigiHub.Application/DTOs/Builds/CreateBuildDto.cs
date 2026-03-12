namespace DigiHub.Application.DTOs.Builds;

public class CreateBuildDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublic { get; set; }
}
