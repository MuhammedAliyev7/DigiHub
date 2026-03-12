using DigiHub.Application.DTOs.Questions;
using FluentValidation;

namespace DigiHub.Application.Validators;

public class AskQuestionDtoValidator : AbstractValidator<AskQuestionDto>
{
    public AskQuestionDtoValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.QuestionText).NotEmpty().MaximumLength(500);
    }
}
