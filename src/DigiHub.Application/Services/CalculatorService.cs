using DigiHub.Application.DTOs.Calculators;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Application.Interfaces.Services;
using DigiHub.Domain.Enums;
using DigiHub.Domain.Exceptions;

namespace DigiHub.Application.Services;

public class CalculatorService : ICalculatorService
{
    private readonly IProductRepository _productRepository;

    public CalculatorService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<BottleneckResponseDto> GetBottleneckAsync(BottleneckRequestDto dto, CancellationToken cancellationToken = default)
    {
        var cpu = await _productRepository.GetByIdAsync(dto.CpuProductId, cancellationToken);
        var gpu = await _productRepository.GetByIdAsync(dto.GpuProductId, cancellationToken);

        if (cpu is null || gpu is null)
            throw new NotFoundException("CPU or GPU not found.");

        if (cpu.ComponentType != ComponentType.CPU || gpu.ComponentType != ComponentType.GPU)
            throw new BadRequestException("Selected products must be CPU and GPU.");

        var cpuScore = cpu.PerformanceScore ?? 100;
        var gpuScore = gpu.PerformanceScore ?? 100;

        var diff = Math.Abs(cpuScore - gpuScore);
        var percentage = Math.Round((decimal)diff / Math.Max(cpuScore, gpuScore) * 100m, 2);

        var message = percentage <= 10 ? "Good match." : percentage <= 20 ? "Acceptable match." : "Potential bottleneck detected.";

        return new BottleneckResponseDto
        {
            BottleneckPercentage = percentage,
            Message = $"{message} Resolution: {dto.Resolution}."
        };
    }

    public async Task<PsuResponseDto> GetPsuAsync(PsuRequestDto dto, CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetByIdsAsync(dto.ProductIds, cancellationToken);
        var estimated = products.Sum(x => x.WattUsage ?? 0);
        var recommended = (int)Math.Ceiling((estimated + 100) * 1.2m / 50m) * 50;

        return new PsuResponseDto
        {
            EstimatedWatt = estimated,
            RecommendedPsuWatt = recommended,
            Recommendation = $"Use at least a {recommended}W PSU."
        };
    }
}
