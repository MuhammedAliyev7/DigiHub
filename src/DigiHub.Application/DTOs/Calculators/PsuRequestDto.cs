namespace DigiHub.Application.DTOs.Calculators;

public class PsuRequestDto
{
    public ICollection<Guid> ProductIds { get; set; } = new List<Guid>();
}
