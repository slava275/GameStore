using FluentValidation;
using GameStore.Application.Features.Genres.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Validation.Genres;

public class GenreUpdateRequestValidator : AbstractValidator<UpdateGenreCommand>
{
    public GenreUpdateRequestValidator()
    {
        RuleFor(g => g.Genre)
            .NotNull().WithMessage("Genre details are required.");

        RuleFor(g => g.Genre)
            .SetValidator(new GenreUpdateFieldsValidator())
            .When(g => g.Genre != null);
    }
}

public class GenreUpdateFieldsValidator : AbstractValidator<GenreUpdateFields>
{
    public GenreUpdateFieldsValidator()
    {
        RuleFor(g => g.Id)
            .NotEmpty().WithMessage("Genre ID is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Genre name is required.")
            .MaximumLength(100).WithMessage("Genre name cannot exceed 100 characters.");
    }
}
