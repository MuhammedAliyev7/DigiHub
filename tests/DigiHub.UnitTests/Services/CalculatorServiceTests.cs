using DigiHub.Application.DTOs.Calculators;
using DigiHub.Application.Interfaces.Repositories;
using DigiHub.Application.Services;
using DigiHub.Domain.Entities;
using DigiHub.Domain.Enums;
using Moq;
using FluentAssertions;

namespace DigiHub.UnitTests.Services;

public class CalculatorServiceTests
{
    [Fact]
    public async Task PsuCalculator_Should_Return_Recommended_Value()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(x => x.GetByIdsAsync(It.IsAny<ICollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>
            {
                new() { WattUsage = 65 },
                new() { WattUsage = 250 },
                new() { WattUsage = 50 }
            });

        var service = new CalculatorService(productRepository.Object);

        var result = await service.GetPsuAsync(new PsuRequestDto
        {
            ProductIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() }
        });

        result.EstimatedWatt.Should().Be(365);
        result.RecommendedPsuWatt.Should().BeGreaterThan(result.EstimatedWatt);
    }

    [Fact]
    public async Task BottleneckCalculator_Should_Return_A_Percentage()
    {
        var cpuId = Guid.NewGuid();
        var gpuId = Guid.NewGuid();

        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(x => x.GetByIdAsync(cpuId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product { Id = cpuId, ComponentType = ComponentType.CPU, PerformanceScore = 180 });
        productRepository.Setup(x => x.GetByIdAsync(gpuId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product { Id = gpuId, ComponentType = ComponentType.GPU, PerformanceScore = 200 });

        var service = new CalculatorService(productRepository.Object);
        var result = await service.GetBottleneckAsync(new BottleneckRequestDto
        {
            CpuProductId = cpuId,
            GpuProductId = gpuId,
            Resolution = "1080p"
        });

        result.BottleneckPercentage.Should().BeGreaterThanOrEqualTo(0);
    }
}
