using System.Security.Claims;
using DigiHub.Application.DTOs.Questions;
using DigiHub.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigiHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _questionService;

    public QuestionsController(IQuestionService questionService)
    {
        _questionService = questionService;
    }

    [HttpGet("product/{productId:guid}")]
    public async Task<IActionResult> GetByProduct(Guid productId, CancellationToken cancellationToken)
        => Ok(await _questionService.GetByProductIdAsync(productId, cancellationToken));

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Ask([FromBody] AskQuestionDto dto, CancellationToken cancellationToken)
        => Ok(await _questionService.AskAsync(dto, GetUserId(), cancellationToken));

    [Authorize(Roles = "Admin")]
    [HttpPost("{questionId:guid}/answer")]
    public async Task<IActionResult> Answer(Guid questionId, [FromBody] AnswerQuestionDto dto, CancellationToken cancellationToken)
        => Ok(await _questionService.AnswerAsync(questionId, dto, cancellationToken));

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
