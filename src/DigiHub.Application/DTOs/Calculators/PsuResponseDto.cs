namespace DigiHub.Application.DTOs.Calculators;

public class PsuResponseDto
{
    public int EstimatedWatt { get; set; }
    public int RecommendedPsuWatt { get; set; }
    public string Recommendation { get; set; } = string.Empty;
}
