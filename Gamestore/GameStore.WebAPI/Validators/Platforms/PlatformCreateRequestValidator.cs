using FluentValidation;
using GameStore.WebAPI.DTOs.Platforms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.Validators.Platforms;

public class PlatformCreateRequestValidator : AbstractValidator<PlatformCreateRequestDto>
{
    public PlatformCreateRequestValidator()
    {
        RuleFor(p => p.Platform)
            .NotNull().WithMessage("Platform details are required.");

        RuleFor(p => p.Platform)
            .SetValidator(new PlatformCreateFieldsValidator())
            .When(p => p.Platform != null);
    }
}

public class PlatformCreateFieldsValidator : AbstractValidator<PlatformCreateFieldsDto>
{
    public PlatformCreateFieldsValidator()
    {
        RuleFor(p => p.Type)
            .NotEmpty().WithMessage("Platform type is required.")
            .MaximumLength(100).WithMessage("Platform type cannot exceed 100 characters.");
    }
}