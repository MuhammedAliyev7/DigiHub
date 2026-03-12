using DigiHub.Application.DTOs.Brands;

namespace DigiHub.Application.Interfaces.Services;

public interface IBrandService
{
    Task<ICollection<BrandResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
