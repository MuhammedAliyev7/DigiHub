namespace DigiHub.Application.DTOs.Questions;

public class AnswerResponseDto
{
    public Guid Id { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
}
