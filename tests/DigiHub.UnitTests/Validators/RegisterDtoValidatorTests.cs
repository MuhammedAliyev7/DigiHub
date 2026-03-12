using DigiHub.Application.DTOs.Auth;
using DigiHub.Application.Validators;
using FluentAssertions;

namespace DigiHub.UnitTests.Validators;

public class RegisterDtoValidatorTests
{
    [Fact]
    public void Should_Fail_When_Email_Is_Invalid()
    {
        var validator = new RegisterDtoValidator();
        var dto = new RegisterDto
        {
            FullName = "Test User",
            Email = "wrong-email",
            Password = "123456"
        };

        var result = validator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Pass_When_Data_Is_Valid()
    {
        var validator = new RegisterDtoValidator();
        var dto = new RegisterDto
        {
            FullName = "Test User",
            Email = "test@example.com",
            Password = "123456"
        };

        var result = validator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }
}
