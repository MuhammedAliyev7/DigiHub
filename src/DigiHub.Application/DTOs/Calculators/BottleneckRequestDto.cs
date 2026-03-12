namespace DigiHub.Application.DTOs.Calculators;

public class BottleneckRequestDto
{
    public Guid CpuProductId { get; set; }
    public Guid GpuProductId { get; set; }
    public string Resolution { get; set; } = "1080p";
}
