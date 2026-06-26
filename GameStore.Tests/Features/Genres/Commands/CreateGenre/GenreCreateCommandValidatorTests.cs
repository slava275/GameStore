using FluentValidation.TestHelper;
using GameStore.Application.Features.Genres.Commands.CreateGenre;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Tests.Features.Genres.Commands.CreateGenre;

public class GenreCreateCommandValidatorTests
{
    private readonly GenreCreateRequestValidator _validator;

    public GenreCreateCommandValidatorTests()
    {
        _validator = new GenreCreateRequestValidator();
    }

    [Fact]
    public void Validate_WhenGenreFieldsIsNull_ShouldHaveValidationError()
    {
        var command = new CreateGenreCommand(null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genre);
    }

    [Fact]
    public void Validate_WhenNameIsEmpty_ShouldHaveValidationError()
    {
        var fields = new GenreCreateFields(string.Empty, null);
        var command = new CreateGenreCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genre.Name);
    }

    [Fact]
    public void Validate_WhenNameExceeds100Characters_ShouldHaveValidationError()
    {
        var longName = new string('A', 101);
        var fields = new GenreCreateFields(longName, null);
        var command = new CreateGenreCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genre.Name);
    }

    [Fact]
    public void Validate_WhenAllFieldsAreValid_ShouldNotHaveAnyValidationErrors()
    {
        var fields = new GenreCreateFields("RPG", Guid.NewGuid());
        var command = new CreateGenreCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
