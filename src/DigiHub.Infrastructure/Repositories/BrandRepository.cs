using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Domain.Entities;
using DigiHub.Infrastructure.Persistence;

namespace DigiHub.Infrastructure.Repositories;

public class BrandRepository : GenericRepository<Brand>, IBrandRepository
{
    public BrandRepository(AppDbContext context) : base(context) { }
}
