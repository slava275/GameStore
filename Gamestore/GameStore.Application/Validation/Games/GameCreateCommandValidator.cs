using FluentValidation;
using GameStore.Application.Features.Games.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Validation.Games;

public class GameCreateRequestValidator : AbstractValidator<CreateGameCommand>
{
    public GameCreateRequestValidator()
    {
        RuleFor(g => g.Game)
            .NotNull().WithMessage("Game details are required.");

        RuleFor(g => g.Game)
            .SetValidator(new GameCreateFieldsValidator())
            .When(g => g.Game != null);

        RuleFor(g => g.Genres)
            .NotNull().WithMessage("Game genres are required.");

        RuleFor(g => g.Platforms)
            .NotNull().WithMessage("Game platforms are required.");
    }
}

public class GameCreateFieldsValidator : AbstractValidator<GameCreateFields>
{
    public GameCreateFieldsValidator()
    {
        RuleFor(g => g.Name)
            .NotEmpty().WithMessage("Game name is required.")
            .MaximumLength(100).WithMessage("Game name must not exceed 100 characters.");

        RuleFor(g => g.Key)
            .MaximumLength(50).WithMessage("Game key must not exceed 50 characters.")
            .Matches("^[a-z0-9-]+$").When(x => !string.IsNullOrWhiteSpace(x.Key))
                .WithMessage("Key can only contain lowercase letters, numbers, and hyphens.");

        RuleFor(g => g.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");
    }
}
