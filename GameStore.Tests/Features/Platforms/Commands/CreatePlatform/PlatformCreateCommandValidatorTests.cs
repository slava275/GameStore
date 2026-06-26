using FluentValidation.TestHelper;
using GameStore.Application.Features.Platforms.Commands.CreatePlatform;

namespace GameStore.Tests.Features.Platforms.Commands.CreatePlatform;

public class PlatformCreateCommandValidatorTests
{
    private readonly PlatformCreateCommandValidator _validator;

    public PlatformCreateCommandValidatorTests()
    {
        _validator = new PlatformCreateCommandValidator();
    }

    [Fact]
    public void Validate_WhenPlatformFieldsIsNull_ShouldHaveValidationError()
    {
        var command = new CreatePlatformCommand(null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platform);
    }

    [Fact]
    public void Validate_WhenTypeIsEmpty_ShouldHaveValidationError()
    {
        var fields = new PlatformCreateFields(string.Empty);
        var command = new CreatePlatformCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platform.Type);
    }

    [Fact]
    public void Validate_WhenTypeExceeds100Characters_ShouldHaveValidationError()
    {
        var longType = new string('A', 101);
        var fields = new PlatformCreateFields(longType);
        var command = new CreatePlatformCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platform.Type);
    }

    [Fact]
    public void Validate_WhenAllFieldsAreValid_ShouldNotHaveAnyValidationErrors()
    {
        var fields = new PlatformCreateFields("Xbox Series X");
        var command = new CreatePlatformCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}