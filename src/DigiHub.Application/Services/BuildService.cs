using DigiHub.Application.DTOs.Builds;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Application.Interfaces.Services;
using DigiHub.Application.Mappings;
using DigiHub.Domain.Entities;
using DigiHub.Domain.Exceptions;

namespace DigiHub.Application.Services;

public class BuildService : IBuildService
{
    private readonly IBuildRepository _buildRepository;
    private readonly IProductRepository _productRepository;

    public BuildService(IBuildRepository buildRepository, IProductRepository productRepository)
    {
        _buildRepository = buildRepository;
        _productRepository = productRepository;
    }

    public async Task<BuildResponseDto> CreateAsync(CreateBuildDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        var build = new PcBuild
        {
            AppUserId = userId,
            Name = dto.Name.Trim(),
            Description = dto.Description,
            IsPublic = dto.IsPublic
        };

        await _buildRepository.AddAsync(build, cancellationToken);
        await _buildRepository.SaveChangesAsync(cancellationToken);

        return build.ToResponseDto();
    }

    public async Task<BuildResponseDto> AddItemAsync(Guid buildId, AddBuildItemDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        var build = await _buildRepository.GetByIdWithItemsAsync(buildId, cancellationToken);
        if (build is null || build.AppUserId != userId)
            throw new ForbiddenException("You cannot modify this build.");

        var product = await _productRepository.GetByIdAsync(dto.ProductId, cancellationToken);
        if (product is null)
            throw new NotFoundException("Product not found.");

        build.Items.Add(new PcBuildItem
        {
            ProductId = product.Id,
            Product = product,
            ComponentType = dto.ComponentType,
            Quantity = dto.Quantity
        });

        build.TotalPrice = build.Items.Sum(x => (x.Product?.Price ?? 0) * x.Quantity);
        build.UpdatedAt = DateTime.UtcNow;

        _buildRepository.Update(build);
        await _buildRepository.SaveChangesAsync(cancellationToken);

        return build.ToResponseDto();
    }

    public async Task<ICollection<BuildResponseDto>> GetPublicBuildsAsync(CancellationToken cancellationToken = default)
    {
        var items = await _buildRepository.GetPublicBuildsAsync(cancellationToken);
        return items.Select(x => x.ToResponseDto()).ToList();
    }
}
