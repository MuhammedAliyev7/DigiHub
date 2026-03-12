using DigiHub.Application.Common;
using DigiHub.Application.DTOs.Products;

namespace DigiHub.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponseDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task<ProductResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResponse<ProductResponseDto>> GetFilteredAsync(ProductFilterDto filter, CancellationToken cancellationToken = default);
}
