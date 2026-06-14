using AutoMapper;
using FluentValidation;
using GameStore.Application.Interfaces.Services;
using GameStore.Domain.Entities;
using GameStore.WebAPI.DTOs.Games;
using GameStore.WebAPI.DTOs.Platforms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameStore.WebAPI.Controllers;

[OutputCache]
[Route("[controller]")]
[ApiController]
public class PlatformsController : ControllerBase
{
    private readonly IPlatformService platformService;
    private readonly IMapper mapper;

    public PlatformsController(IPlatformService platformService, IMapper mapper)
    {
        this.platformService = platformService;
        this.mapper = mapper;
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

        var platform = mapper.Map<Platform>(requestDto.Platform);

        await platformService.CreateAsync(platform);

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PlatformResponseDto>> GetById(Guid id)
    {
        var platformEntity = await platformService.GetByIdAsync(id);

        var platformDto = mapper.Map<PlatformResponseDto>(platformEntity);
        return Ok(platformDto);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlatformResponseDto>>> GetAll()
    {
        var platformEntities = await platformService.GetAllAsync();

        var platformDtos = mapper.Map<IEnumerable<PlatformResponseDto>>(platformEntities);
        return Ok(platformDtos);
    }

    [HttpGet("{id}/games")]
    public async Task<ActionResult<IEnumerable<GameResponseDto>>> GetGamesByPlatformId(Guid id,
        [FromServices] IGameService gameService)
    {
        var gameEntities = await gameService.GetGamesByPlatformIdAsync(id);

        var gameDtos = mapper.Map<IEnumerable<GameResponseDto>>(gameEntities);
        return Ok(gameDtos);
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

        var platform = mapper.Map<Platform>(requestDto.Platform);

        await platformService.UpdateAsync(platform);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await platformService.DeleteByIdAsync(id);
        return NoContent();
    }
}
