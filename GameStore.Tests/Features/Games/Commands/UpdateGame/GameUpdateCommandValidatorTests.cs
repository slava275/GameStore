using FluentValidation.TestHelper;
using GameStore.Application.Features.Games.Commands.UpdateGame;

namespace GameStore.Tests.Features.Games.Commands.UpdateGame;

public class GameUpdateCommandValidatorTests
{
    private readonly GameUpdateRequestValidator _validator;

    public GameUpdateCommandValidatorTests()
    {
        _validator = new GameUpdateRequestValidator();
    }

    [Fact]
    public void Validate_WhenGameFieldsIsNull_ShouldHaveValidationError()
    {
        var command = new UpdateGameCommand(null, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game);
    }

    [Fact]
    public void Validate_WhenGenresIsNull_ShouldHaveValidationError()
    {
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom", "Desc", "doom");
        var command = new UpdateGameCommand(fields, null, new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genres);
    }

    [Fact]
    public void Validate_WhenPlatformsIsNull_ShouldHaveValidationError()
    {
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom", "Desc", "doom");
        var command = new UpdateGameCommand(fields, new List<Guid>(), null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platforms);
    }

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var fields = new GameUpdateFields(Guid.Empty, "Doom", "Desc", "doom");
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Id);
    }

    [Fact]
    public void Validate_WhenNameIsEmpty_ShouldHaveValidationError()
    {
        var fields = new GameUpdateFields(Guid.NewGuid(), string.Empty, "Desc", "doom");
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Name);
    }

    [Fact]
    public void Validate_WhenNameExceeds100Characters_ShouldHaveValidationError()
    {
        var longName = new string('A', 101);
        var fields = new GameUpdateFields(Guid.NewGuid(), longName, "Desc", "doom");
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Name);
    }

    [Fact]
    public void Validate_WhenKeyIsEmpty_ShouldHaveValidationError()
    {
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom", "Desc", string.Empty);
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Key);
    }

    [Fact]
    public void Validate_WhenKeyExceeds50Characters_ShouldHaveValidationError()
    {
        var longKey = new string('a', 51);
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom", "Desc", longKey);
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Key);
    }

    [Theory]
    [InlineData("Doom Eternal")]
    [InlineData("doom_eternal")]
    [InlineData("DOOM")]
    [InlineData("doom!")]
    public void Validate_WhenKeyContainsInvalidCharacters_ShouldHaveValidationError(string invalidKey)
    {
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom", invalidKey, "Desc");
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Key);
    }

    [Theory]
    [InlineData("doom")]
    [InlineData("witcher-3")]
    [InlineData("gta5")]
    public void Validate_WhenKeyIsValid_ShouldNotHaveValidationError(string validKey)
    {
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom", validKey, "Desc");
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Game.Key);
    }

    [Fact]
    public void Validate_WhenDescriptionExceeds1000Characters_ShouldHaveValidationError()
    {
        var longDescription = new string('A', 1001);
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom", "doom", longDescription);
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Description);
    }

    [Fact]
    public void Validate_WhenAllFieldsAreValid_ShouldNotHaveAnyValidationErrors()
    {
        var fields = new GameUpdateFields(Guid.NewGuid(), "Doom Eternal", "doom-eternal", "Rip and tear");
        var command = new UpdateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}