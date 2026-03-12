using DigiHub.Domain.Entities;

namespace DigiHub.Application.Interfaces.Repositories;

public interface IQuestionRepository : IGenericRepository<ProductQuestion>
{
    Task<ICollection<ProductQuestion>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<ProductQuestion?> GetWithAnswersAsync(Guid id, CancellationToken cancellationToken = default);
}
