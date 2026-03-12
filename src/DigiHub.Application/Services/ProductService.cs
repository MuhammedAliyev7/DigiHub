using DigiHub.Application.Common;
using DigiHub.Application.DTOs.Products;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Application.Interfaces.Services;
using DigiHub.Application.Mappings;
using DigiHub.Domain.Entities;
using DigiHub.Domain.Exceptions;

namespace DigiHub.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            Category = dto.Category,
            ComponentType = dto.ComponentType,
            BrandId = dto.BrandId,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            ImageUrl = dto.ImageUrl,
            PerformanceScore = dto.PerformanceScore,
            WattUsage = dto.WattUsage,
            Socket = dto.Socket,
            RamType = dto.RamType,
            FormFactor = dto.FormFactor
        };

        await _productRepository.AddAsync(entity, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        var saved = await _productRepository.GetByIdAsync(entity.Id, cancellationToken) ?? entity;
        return saved.ToResponseDto();
    }

    public async Task<ProductResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            throw new NotFoundException("Product not found.");

        return product.ToResponseDto();
    }

    public async Task<PagedResponse<ProductResponseDto>> GetFilteredAsync(ProductFilterDto filter, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _productRepository.GetFilteredAsync(filter, cancellationToken);
        return new PagedResponse<ProductResponseDto>
        {
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
            Items = items.Select(x => x.ToResponseDto()).ToList()
        };
    }
}
