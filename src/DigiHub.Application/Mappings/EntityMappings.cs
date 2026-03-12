using DigiHub.Application.DTOs.Brands;
using DigiHub.Application.DTOs.Builds;
using DigiHub.Application.DTOs.Products;
using DigiHub.Application.DTOs.Questions;
using DigiHub.Domain.Entities;

namespace DigiHub.Application.Mappings;

public static class EntityMappings
{
    public static BrandResponseDto ToResponseDto(this Brand entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Country = entity.Country,
        LogoUrl = entity.LogoUrl
    };

    public static ProductResponseDto ToResponseDto(this Product entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        Category = entity.Category,
        ComponentType = entity.ComponentType,
        BrandName = entity.Brand?.Name ?? string.Empty,
        Price = entity.Price,
        StockQuantity = entity.StockQuantity,
        ImageUrl = entity.ImageUrl,
        WattUsage = entity.WattUsage,
        PerformanceScore = entity.PerformanceScore
    };

    public static BuildResponseDto ToResponseDto(this PcBuild entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        IsPublic = entity.IsPublic,
        TotalPrice = entity.TotalPrice,
        Items = entity.Items.Select(i => new BuildItemResponseDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? string.Empty,
            ComponentType = i.ComponentType,
            Quantity = i.Quantity,
            UnitPrice = i.Product?.Price ?? 0
        }).ToList()
    };

    public static QuestionResponseDto ToResponseDto(this ProductQuestion entity) => new()
    {
        Id = entity.Id,
        QuestionText = entity.QuestionText,
        Answers = entity.Answers.Select(a => new AnswerResponseDto
        {
            Id = a.Id,
            AnswerText = a.AnswerText,
            IsAiGenerated = a.IsAiGenerated
        }).ToList()
    };
}
