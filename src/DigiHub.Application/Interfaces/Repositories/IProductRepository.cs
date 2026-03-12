using DigiHub.Application.DTOs.Products;
using DigiHub.Domain.Entities;

namespace DigiHub.Application.Interfaces.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<(ICollection<Product> Items, int TotalCount)> GetFilteredAsync(ProductFilterDto filter, CancellationToken cancellationToken = default);
    Task<ICollection<Product>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken cancellationToken = default);
}
