using FluentValidation;
using GameStore.Application.DTOs.Games;
using GameStore.Application.DTOs.Platforms;
using GameStore.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameStore.WebAPI.Controllers;

[OutputCache]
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

    [HttpGet("{id}")]
    public async Task<ActionResult<PlatformResponseDto>> GetById(Guid id)
    {
        var platform = await platformService.GetByIdAsync(id);
        return Ok(platform);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlatformResponseDto>>> GetAll()
    {
        var platforms = await platformService.GetAllAsync();
        return Ok(platforms);
    }

    [HttpGet("{id}/games")]
    public async Task<ActionResult<IEnumerable<GameResponseDto>>> GetGamesByPlatformId(Guid id,
        [FromServices] IGameService gameService)
    {
        var games = await gameService.GetGamesByPlatformIdAsync(id);
        return Ok(games);
    }

    [HttpPut]
    public async Task<IActionResult> Update(PlatformUpdateRequestDto requestDto,
        [FromServices] IValidator<PlatformUpdateRequestDto> validator)
    {
        var validationResult = await validator.ValidateAsync(requestDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        await platformService.UpdateAsync(requestDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await platformService.DeleteByIdAsync(id);
        return NoContent();
    }
}
