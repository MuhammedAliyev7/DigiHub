namespace DigiHub.Application.DTOs.Questions;

public class AnswerQuestionDto
{
    public string AnswerText { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
}
