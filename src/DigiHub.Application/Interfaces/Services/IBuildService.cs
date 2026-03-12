using DigiHub.Application.DTOs.Builds;

namespace DigiHub.Application.Interfaces.Services;

public interface IBuildService
{
    Task<BuildResponseDto> CreateAsync(CreateBuildDto dto, Guid userId, CancellationToken cancellationToken = default);
    Task<BuildResponseDto> AddItemAsync(Guid buildId, AddBuildItemDto dto, Guid userId, CancellationToken cancellationToken = default);
    Task<ICollection<BuildResponseDto>> GetPublicBuildsAsync(CancellationToken cancellationToken = default);
}
