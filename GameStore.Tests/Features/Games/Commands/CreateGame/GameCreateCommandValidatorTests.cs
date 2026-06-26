using FluentValidation.TestHelper;
using GameStore.Application.Features.Games.Commands.CreateGame;

namespace GameStore.Tests.Features.Games.Commands.CreateGame;

public class GameCreateCommandValidatorTests
{
    private readonly GameCreateRequestValidator _validator;

    public GameCreateCommandValidatorTests()
    {
        _validator = new GameCreateRequestValidator();
    }

    [Fact]
    public void Validate_WhenGameFieldsIsNull_ShouldHaveValidationError()
    {
        var command = new CreateGameCommand(null, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game);
    }

    [Fact]
    public void Validate_WhenGenresIsNull_ShouldHaveValidationError()
    {
        var command = new CreateGameCommand(new GameCreateFields("Doom", "doom", "Desc"), null, new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genres);
    }

    [Fact]
    public void Validate_WhenPlatformsIsNull_ShouldHaveValidationError()
    {
        var command = new CreateGameCommand(new GameCreateFields("Doom", "doom", "Desc"), new List<Guid>(), null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Platforms);
    }

    [Fact]
    public void Validate_WhenNameIsEmpty_ShouldHaveValidationError()
    {
        var fields = new GameCreateFields(string.Empty, "doom", "Desc");
        var command = new CreateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Name);
    }

    [Fact]
    public void Validate_WhenNameExceeds100Characters_ShouldHaveValidationError()
    {
        var longName = new string('A', 101);
        var fields = new GameCreateFields(longName, longName.ToLower(), "Desc");
        var command = new CreateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Name);
    }

    [Fact]
    public void Validate_WhenKeyExceeds50Characters_ShouldHaveValidationError()
    {
        var longKey = new string('a', 51);
        var fields = new GameCreateFields("Doom", "doom", "Desc") { Key = longKey };
        var command = new CreateGameCommand(fields, new List<Guid>(), new List<Guid>());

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
        var fields = new GameCreateFields("Doom", invalidKey, "Desc");
        var command = new CreateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Key);
    }

    [Theory]
    [InlineData("doom")]
    [InlineData("witcher-3")]
    [InlineData("gta5")]
    public void Validate_WhenKeyIsValid_ShouldNotHaveValidationError(string validKey)
    {
        var fields = new GameCreateFields("Doom", validKey, "Desc");
        var command = new CreateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Game.Key);
    }

    [Fact]
    public void Validate_WhenDescriptionExceeds1000Characters_ShouldHaveValidationError()
    {
        var longDescription = new string('A', 1001);
        var fields = new GameCreateFields("Doom", "doom", longDescription);
        var command = new CreateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Game.Description);
    }

    [Fact]
    public void Validate_WhenAllFieldsAreValid_ShouldNotHaveAnyValidationErrors()
    {
        var fields = new GameCreateFields("Doom Eternal", "doom-eternal", "Rip and tear");
        var command = new CreateGameCommand(fields, new List<Guid>(), new List<Guid>());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}