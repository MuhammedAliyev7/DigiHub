using DigiHub.Domain.Common;

namespace DigiHub.Domain.Entities;

public class ProductAnswer : AuditableEntity
{
    public Guid ProductQuestionId { get; set; }
    public ProductQuestion ProductQuestion { get; set; } = null!;

    public string AnswerText { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
}
