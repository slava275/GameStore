using FluentValidation.TestHelper;
using GameStore.Application.Features.Platforms.Commands.UpdatePlatform;

namespace GameStore.Tests.Features.Platforms.Commands.UpdatePlatform;

public class PlatformUpdateCommandValidatorTests
{
    private readonly PlatformUpdateCommandValidator _validator;

    public PlatformUpdateCommandValidatorTests()
    {
        _validator = new PlatformUpdateCommandValidator();
    }

    [Fact]
    public void Validate_WhenPlatformFieldsIsNull_ShouldHaveValidationError()
    {
        var command = new UpdatePlatformCommand(null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platform);
    }

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var fields = new PlatformUpdateFields(Guid.Empty, "PS5");
        var command = new UpdatePlatformCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platform.Id);
    }

    [Fact]
    public void Validate_WhenTypeIsEmpty_ShouldHaveValidationError()
    {
        var fields = new PlatformUpdateFields(Guid.NewGuid(), string.Empty);
        var command = new UpdatePlatformCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platform.Type);
    }

    [Fact]
    public void Validate_WhenTypeExceeds100Characters_ShouldHaveValidationError()
    {
        var longType = new string('A', 101);
        var fields = new PlatformUpdateFields(Guid.NewGuid(), longType);
        var command = new UpdatePlatformCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platform.Type);
    }

    [Fact]
    public void Validate_WhenAllFieldsAreValid_ShouldNotHaveAnyValidationErrors()
    {
        var fields = new PlatformUpdateFields(Guid.NewGuid(), "Nintendo Switch");
        var command = new UpdatePlatformCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}