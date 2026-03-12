using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Domain.Entities;
using DigiHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigiHub.Infrastructure.Repositories;

public class QuestionRepository : GenericRepository<ProductQuestion>, IQuestionRepository
{
    public QuestionRepository(AppDbContext context) : base(context) { }

    public async Task<ICollection<ProductQuestion>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        => await DbSet.Include(x => x.Answers).Where(x => x.ProductId == productId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<ProductQuestion?> GetWithAnswersAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.Include(x => x.Answers).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
