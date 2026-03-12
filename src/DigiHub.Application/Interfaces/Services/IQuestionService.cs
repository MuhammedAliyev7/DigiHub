using DigiHub.Application.DTOs.Questions;

namespace DigiHub.Application.Interfaces.Services;

public interface IQuestionService
{
    Task<QuestionResponseDto> AskAsync(AskQuestionDto dto, Guid userId, CancellationToken cancellationToken = default);
    Task<QuestionResponseDto> AnswerAsync(Guid questionId, AnswerQuestionDto dto, CancellationToken cancellationToken = default);
    Task<ICollection<QuestionResponseDto>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
}
