using DigiHub.Domain.Entities;

namespace DigiHub.Application.Interfaces.Repositories;

public interface IBuildRepository : IGenericRepository<PcBuild>
{
    Task<PcBuild?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ICollection<PcBuild>> GetPublicBuildsAsync(CancellationToken cancellationToken = default);
}
