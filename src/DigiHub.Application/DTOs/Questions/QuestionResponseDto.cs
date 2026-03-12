namespace DigiHub.Application.DTOs.Questions;

public class QuestionResponseDto
{
    public Guid Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public IReadOnlyCollection<AnswerResponseDto> Answers { get; set; } = Array.Empty<AnswerResponseDto>();
}
