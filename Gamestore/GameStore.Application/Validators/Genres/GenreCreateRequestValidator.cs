using FluentValidation;
using GameStore.Application.DTOs.Genres;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Validators.Genres;

public class GenreCreateRequestValidator : AbstractValidator<GenreCreateRequestDto>
{
    public GenreCreateRequestValidator()
    {
        RuleFor(g => g.Genre)
            .NotNull().WithMessage("Genre details are required.");

        RuleFor(g => g.Genre)
            .SetValidator(new GenreCreateFieldsValidator())
            .When(g => g.Genre != null);
    }
}

public class GenreCreateFieldsValidator : AbstractValidator<GenreCreateFieldsDto>
{
    public GenreCreateFieldsValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Genre name is required.")
            .MaximumLength(100).WithMessage("Genre name cannot exceed 100 characters.");

    }
}