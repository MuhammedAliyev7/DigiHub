using DigiHub.Application.DTOs.Products;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Domain.Entities;
using DigiHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigiHub.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public override async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.Include(x => x.Brand).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<(ICollection<Product> Items, int TotalCount)> GetFilteredAsync(ProductFilterDto filter, CancellationToken cancellationToken = default)
    {
        var query = DbSet.Include(x => x.Brand).Include(x => x.Discounts).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(search) || x.Description.ToLower().Contains(search));
        }
        if (filter.Category.HasValue)
            query = query.Where(x => x.Category == filter.Category.Value);
        if (filter.ComponentType.HasValue)
            query = query.Where(x => x.ComponentType == filter.ComponentType.Value);
        if (filter.BrandId.HasValue)
            query = query.Where(x => x.BrandId == filter.BrandId.Value);
        if (filter.DiscountOnly)
        {
            var now = DateTime.UtcNow;
            query = query.Where(x => x.Discounts.Any(d => d.StartDate <= now && d.EndDate >= now));
        }

        query = filter.SortBy.ToLower() switch
        {
            "price" => query.OrderBy(x => x.Price),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public async Task<ICollection<Product>> GetByIdsAsync(ICollection<Guid> ids, CancellationToken cancellationToken = default)
        => await DbSet.Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
}
