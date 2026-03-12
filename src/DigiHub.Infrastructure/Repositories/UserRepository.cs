using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Domain.Entities;
using DigiHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigiHub.Infrastructure.Repositories;

public class UserRepository : GenericRepository<AppUser>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
}
