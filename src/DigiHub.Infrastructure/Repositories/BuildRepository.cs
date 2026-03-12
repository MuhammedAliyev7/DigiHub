using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Domain.Entities;
using DigiHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigiHub.Infrastructure.Repositories;

public class BuildRepository : GenericRepository<PcBuild>, IBuildRepository
{
    public BuildRepository(AppDbContext context) : base(context) { }

    public async Task<PcBuild?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.Include(x => x.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<ICollection<PcBuild>> GetPublicBuildsAsync(CancellationToken cancellationToken = default)
        => await DbSet.Include(x => x.Items).ThenInclude(i => i.Product).Where(x => x.IsPublic).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
}
