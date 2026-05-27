using FluentValidation;
using GameStore.Application.DTOs.Platforms;
using GameStore.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
public class PlatformsController : ControllerBase
{
    private readonly IPlatformService platformService;

    public PlatformsController(IPlatformService platformService)
    {
        this.platformService = platformService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(PlatformCreateRequestDto requestDto,
        [FromServices] IValidator<PlatformCreateRequestDto> validator)
    {
        var validationResult = await validator.ValidateAsync(requestDto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        await platformService.CreateAsync(requestDto);
        return StatusCode(StatusCodes.Status201Created);
    }
}
