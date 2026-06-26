using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Commands.UpdatePlatform;

public class PlatformUpdateCommandValidator : AbstractValidator<UpdatePlatformCommand>
{
    public PlatformUpdateCommandValidator()
    {
        RuleFor(p => p.Platform)
            .NotNull().WithMessage("Platform details are required.");

        RuleFor(p => p.Platform)
            .SetValidator(new PlatformUpdateFieldsValidator())
            .When(p => p.Platform != null);
    }
}

public class PlatformUpdateFieldsValidator : AbstractValidator<PlatformUpdateFields>
{
    public PlatformUpdateFieldsValidator()
    {
        RuleFor(p => p.Id)
            .NotEmpty().WithMessage("Platform ID is required.");

        RuleFor(p => p.Type)
            .NotEmpty().WithMessage("Platform type is required.")
            .MaximumLength(100).WithMessage("Platform type cannot exceed 100 characters.");
    }
}