using DigiHub.Application.DTOs.Brands;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Application.Interfaces.Services;
using DigiHub.Application.Mappings;

namespace DigiHub.Application.Services;

public class BrandService : IBrandService
{
    private readonly IBrandRepository _brandRepository;

    public BrandService(IBrandRepository brandRepository)
    {
        _brandRepository = brandRepository;
    }

    public async Task<ICollection<BrandResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _brandRepository.GetAllAsync(cancellationToken);
        return items.Select(x => x.ToResponseDto()).ToList();
    }
}
