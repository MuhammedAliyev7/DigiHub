using DigiHub.Application.DTOs.Builds;
using FluentValidation;

namespace DigiHub.Application.Validators;

public class CreateBuildDtoValidator : AbstractValidator<CreateBuildDto>
{
    public CreateBuildDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
    }
}
