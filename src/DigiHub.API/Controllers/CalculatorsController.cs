using DigiHub.Application.DTOs.Calculators;
using DigiHub.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace DigiHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculatorsController : ControllerBase
{
    private readonly ICalculatorService _calculatorService;

    public CalculatorsController(ICalculatorService calculatorService)
    {
        _calculatorService = calculatorService;
    }

    [HttpPost("bottleneck")]
    public async Task<IActionResult> Bottleneck([FromBody] BottleneckRequestDto dto, CancellationToken cancellationToken)
        => Ok(await _calculatorService.GetBottleneckAsync(dto, cancellationToken));

    [HttpPost("psu")]
    public async Task<IActionResult> Psu([FromBody] PsuRequestDto dto, CancellationToken cancellationToken)
        => Ok(await _calculatorService.GetPsuAsync(dto, cancellationToken));
}
