using FluentValidation;
using GameStore.Application.Features.Games.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Validation.Games;

public class GameUpdateRequestValidator : AbstractValidator<UpdateGameCommand>
{
    public GameUpdateRequestValidator()
    {
        RuleFor(g => g.Game)
            .NotNull().WithMessage("Game details are required.");

        RuleFor(g => g.Game)
            .SetValidator(new GameUpdateFieldsValidator())
            .When(g => g.Game != null);

        RuleFor(g => g.Genres)
            .NotNull().WithMessage("Game genres are required.");

        RuleFor(g => g.Platforms)
            .NotNull().WithMessage("Game platforms are required.");
    }
}

public class GameUpdateFieldsValidator : AbstractValidator<GameUpdateFields>
{
    public GameUpdateFieldsValidator()
    {
        RuleFor(g => g.Id)
            .NotEmpty().WithMessage("Game ID is required.");

        RuleFor(g => g.Name)
            .NotEmpty().WithMessage("Game name is required.")
            .MaximumLength(100).WithMessage("Game name cannot exceed 100 characters.");

        RuleFor(g => g.Key)
            .NotEmpty().WithMessage("Game key is required.")
            .MaximumLength(50).WithMessage("Game key cannot exceed 50 characters.")
            .Matches("^[a-z0-9-]+$").When(x => !string.IsNullOrWhiteSpace(x.Key))
                .WithMessage("Key can only contain lowercase letters, numbers, and hyphens.");

        RuleFor(g => g.Description)
            .MaximumLength(1000).WithMessage("Game description cannot exceed 1000 characters.");
    }
}
