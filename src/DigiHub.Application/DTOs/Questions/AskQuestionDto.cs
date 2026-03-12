namespace DigiHub.Application.DTOs.Questions;

public class AskQuestionDto
{
    public Guid ProductId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
}
