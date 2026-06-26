using FluentValidation.TestHelper;
using GameStore.Application.Features.Genres.Commands.UpdateGenre;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Tests.Features.Genres.Commands.UpdateGenre;

public class GenreUpdateCommandValidatorTests
{
    private readonly GenreUpdateRequestValidator _validator;

    public GenreUpdateCommandValidatorTests()
    {
        _validator = new GenreUpdateRequestValidator();
    }

    [Fact]
    public void Validate_WhenGenreFieldsIsNull_ShouldHaveValidationError()
    {
        var command = new UpdateGenreCommand(null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genre);
    }

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var fields = new GenreUpdateFields(Guid.Empty, "RPG", null);
        var command = new UpdateGenreCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genre.Id);
    }

    [Fact]
    public void Validate_WhenNameIsEmpty_ShouldHaveValidationError()
    {
        var fields = new GenreUpdateFields(Guid.NewGuid(), string.Empty, null);
        var command = new UpdateGenreCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genre.Name);
    }

    [Fact]
    public void Validate_WhenNameExceeds100Characters_ShouldHaveValidationError()
    {
        var longName = new string('A', 101);
        var fields = new GenreUpdateFields(Guid.NewGuid(), longName, null);
        var command = new UpdateGenreCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Genre.Name);
    }

    [Fact]
    public void Validate_WhenAllFieldsAreValid_ShouldNotHaveAnyValidationErrors()
    {
        var fields = new GenreUpdateFields(Guid.NewGuid(), "Action", Guid.NewGuid());
        var command = new UpdateGenreCommand(fields);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
