using AutoMapper;
using FluentValidation;
using GameStore.Application.Interfaces.Services;
using GameStore.Domain.Entities;
using GameStore.WebAPI.DTOs.Games;
using GameStore.WebAPI.DTOs.Genres;
using GameStore.WebAPI.DTOs.Platforms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameStore.WebAPI.Controllers;

[OutputCache]
[Route("[controller]")]
[ApiController]
public class GamesController : ControllerBase
{
    private readonly IGameService gameService;
    private readonly IMapper mapper;

    public GamesController(IGameService gameService, IMapper mapper)
    {
        this.gameService = gameService;
        this.mapper = mapper;
    }

    [HttpPost]
    public async Task<IActionResult> Create(GameCreateRequestDto requestDto,
        [FromServices] IValidator<GameCreateRequestDto> validator)
    {
        var validationResult = await validator.ValidateAsync(requestDto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        var gameEntity = mapper.Map<Game>(requestDto.Game);

        await gameService.CreateAsync(gameEntity, requestDto.Genres, requestDto.Platforms);

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpGet("{key}")]
    public async Task<ActionResult<GameResponseDto>> GetByKey(string key)
    {
        var gameEntity = await gameService.GetByKeyAsync(key);

        var gameDto = mapper.Map<GameResponseDto>(gameEntity);
        return Ok(gameDto);
    }

    [HttpGet("{key}/file")]
    public async Task<IActionResult> DownloadFile(string key)
    {
        var (fileContents, fileName) = await gameService.DownloadGameFileAsync(key);
        return File(fileContents, "application/octet-stream", fileName);
    }

    [HttpGet("find/{id}")]
    public async Task<ActionResult<GameResponseDto>> GetById(Guid id)
    {
        var gameEntity = await gameService.GetByIdAsync(id);

        var gameDto = mapper.Map<GameResponseDto>(gameEntity);
        return Ok(gameDto);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameResponseDto>>> GetAll()
    {
        var gameEntities = await gameService.GetAllAsync();

        var gameDtos = mapper.Map<IEnumerable<GameResponseDto>>(gameEntities);
        return Ok(gameDtos);
    }

    [HttpGet("{key}/genres")]
    public async Task<ActionResult<IEnumerable<GenreResponseDto>>> GetGenresByGameKey(string key,
        [FromServices] IGenreService genreService)
    {
        var genreEntities = await genreService.GetByGameKeyAsync(key);

        var genreDtos = mapper.Map<IEnumerable<GenreResponseDto>>(genreEntities);
        return Ok(genreDtos);
    }

    [HttpGet("{key}/platforms")]
    public async Task<ActionResult<IEnumerable<PlatformResponseDto>>> GetPlatformsByGameKey(string key,
        [FromServices] IPlatformService platformService)
    {
        var platformEntities = await platformService.GetByGameKeyAsync(key);

        var platformDtos = mapper.Map<IEnumerable<PlatformResponseDto>>(platformEntities);
        return Ok(platformDtos);
    }

    [HttpPut]
    public async Task<IActionResult> Update(GameUpdateRequestDto requestDto,
        [FromServices] IValidator<GameUpdateRequestDto> validator)
    {
        var validationResult = await validator.ValidateAsync(requestDto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        var gameEntity = mapper.Map<Game>(requestDto.Game);

        await gameService.UpdateAsync(gameEntity, requestDto.Genres, requestDto.Platforms);

        return NoContent();
    }

    [HttpDelete("{key}")]
    public async Task<IActionResult> Delete(string key)
    {
        await gameService.DeleteByKeyAsync(key);
        return NoContent();
    }
}
