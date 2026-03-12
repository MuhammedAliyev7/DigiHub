using DigiHub.Application.DTOs.Calculators;

namespace DigiHub.Application.Interfaces.Services;

public interface ICalculatorService
{
    Task<BottleneckResponseDto> GetBottleneckAsync(BottleneckRequestDto dto, CancellationToken cancellationToken = default);
    Task<PsuResponseDto> GetPsuAsync(PsuRequestDto dto, CancellationToken cancellationToken = default);
}
