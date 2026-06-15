using FluentValidation;
using GameStore.Application.Features.Platforms.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Validation.Platforms;

public class PlatformCreateCommandValidator : AbstractValidator<CreatePlatformCommand>
{
    public PlatformCreateCommandValidator()
    {
        RuleFor(p => p.Platform)
            .NotNull().WithMessage("Platform details are required.");

        RuleFor(p => p.Platform)
            .SetValidator(new PlatformCreateFieldsValidator())
            .When(p => p.Platform != null);
    }
}

public class PlatformCreateFieldsValidator : AbstractValidator<PlatformCreateFields>
{
    public PlatformCreateFieldsValidator()
    {
        RuleFor(p => p.Type)
            .NotEmpty().WithMessage("Platform type is required.")
            .MaximumLength(100).WithMessage("Platform type cannot exceed 100 characters.");
    }
}