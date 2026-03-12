using DigiHub.Application.DTOs.Questions;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Application.Interfaces.Services;
using DigiHub.Application.Mappings;
using DigiHub.Domain.Entities;
using DigiHub.Domain.Exceptions;

namespace DigiHub.Application.Services;

public class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IProductRepository _productRepository;

    public QuestionService(IQuestionRepository questionRepository, IProductRepository productRepository)
    {
        _questionRepository = questionRepository;
        _productRepository = productRepository;
    }

    public async Task<QuestionResponseDto> AskAsync(AskQuestionDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(dto.ProductId, cancellationToken);
        if (product is null)
            throw new NotFoundException("Product not found.");

        var entity = new ProductQuestion
        {
            ProductId = dto.ProductId,
            AppUserId = userId,
            QuestionText = dto.QuestionText.Trim()
        };

        await _questionRepository.AddAsync(entity, cancellationToken);
        await _questionRepository.SaveChangesAsync(cancellationToken);

        return entity.ToResponseDto();
    }

    public async Task<QuestionResponseDto> AnswerAsync(Guid questionId, AnswerQuestionDto dto, CancellationToken cancellationToken = default)
    {
        var question = await _questionRepository.GetWithAnswersAsync(questionId, cancellationToken);
        if (question is null)
            throw new NotFoundException("Question not found.");

        question.Answers.Add(new ProductAnswer
        {
            AnswerText = dto.AnswerText.Trim(),
            IsAiGenerated = dto.IsAiGenerated
        });

        _questionRepository.Update(question);
        await _questionRepository.SaveChangesAsync(cancellationToken);

        return question.ToResponseDto();
    }

    public async Task<ICollection<QuestionResponseDto>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var questions = await _questionRepository.GetByProductIdAsync(productId, cancellationToken);
        return questions.Select(x => x.ToResponseDto()).ToList();
    }
}
