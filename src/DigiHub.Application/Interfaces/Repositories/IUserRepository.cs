using DigiHub.Domain.Entities;

namespace DigiHub.Application.Interfaces.Repositories;

public interface IUserRepository : IGenericRepository<AppUser>
{
    Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
