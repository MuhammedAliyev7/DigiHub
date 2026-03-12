using DigiHub.Application.DTOs.Calculators;
using FluentValidation;

namespace DigiHub.Application.Validators;

public class BottleneckRequestDtoValidator : AbstractValidator<BottleneckRequestDto>
{
    public BottleneckRequestDtoValidator()
    {
        RuleFor(x => x.CpuProductId).NotEmpty();
        RuleFor(x => x.GpuProductId).NotEmpty();
        RuleFor(x => x.Resolution).NotEmpty();
    }
}
