using System.Security.Claims;
using DigiHub.Application.DTOs.Builds;
using DigiHub.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigiHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BuildsController : ControllerBase
{
    private readonly IBuildService _buildService;

    public BuildsController(IBuildService buildService)
    {
        _buildService = buildService;
    }

    [HttpGet("public")]
    public async Task<IActionResult> GetPublic(CancellationToken cancellationToken)
        => Ok(await _buildService.GetPublicBuildsAsync(cancellationToken));

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBuildDto dto, CancellationToken cancellationToken)
        => Ok(await _buildService.CreateAsync(dto, GetUserId(), cancellationToken));

    [Authorize]
    [HttpPost("{buildId:guid}/items")]
    public async Task<IActionResult> AddItem(Guid buildId, [FromBody] AddBuildItemDto dto, CancellationToken cancellationToken)
        => Ok(await _buildService.AddItemAsync(buildId, dto, GetUserId(), cancellationToken));

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
