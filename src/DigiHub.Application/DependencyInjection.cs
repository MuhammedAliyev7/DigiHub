using DigiHub.Application.Interfaces.Services;
using DigiHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DigiHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IBuildService, BuildService>();
        services.AddScoped<ICalculatorService, CalculatorService>();
        services.AddScoped<IQuestionService, QuestionService>();
        return services;
    }
}
