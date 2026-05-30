using FluentValidation;
using GameStore.Application.DTOs.Games;
using GameStore.Application.DTOs.Genres;
using GameStore.Application.DTOs.Platforms;
using GameStore.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameStore.WebAPI.Controllers;

[OutputCache]
[Route("[controller]")]
[ApiController]
public class GamesController : ControllerBase
{
    private readonly IGameService gameRepository;

    public GamesController(IGameService gameRepository)
    {
        this.gameRepository = gameRepository;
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

        await gameRepository.CreateAsync(requestDto);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpGet("{key}")]
    public async Task<ActionResult<GameResponseDto>> GetByKey(string key)
    {
        var game = await gameRepository.GetByKeyAsync(key);
        return Ok(game);
    }

    [HttpGet("{key}/file")]
    public async Task<IActionResult> DownloadFile(string key)
    {
        var (fileContents, fileName) = await gameRepository.DownloadGameFileAsync(key);
        return File(fileContents, "application/octet-stream", fileName);
    }

    [HttpGet("find/{id}")]
    public async Task<ActionResult<GameResponseDto>> GetById(Guid id)
    {
        var game = await gameRepository.GetByIdAsync(id);
        return Ok(game);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameResponseDto>>> GetAll()
    {
        var games = await gameRepository.GetAllAsync();
        return Ok(games);
    }

    [HttpGet("{key}/genres")]
    public async Task<ActionResult<IEnumerable<GenreResponseDto>>> GetGenresByGameKey(string key,
        [FromServices] IGenreService genreService)
    {
        var genres = await genreService.GetByGameKeyAsync(key);
        return Ok(genres);
    }

    [HttpGet("{key}/platforms")]
    public async Task<ActionResult<IEnumerable<PlatformResponseDto>>> GetPlatformsByGameKey(string key,
        [FromServices] IPlatformService platformService)
    {
        var platforms = await platformService.GetByGameKeyAsync(key);
        return Ok(platforms);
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

        await gameRepository.UpdateAsync(requestDto);
        return NoContent();
    }

    [HttpDelete("{key}")]
    public async Task<IActionResult> Delete(string key)
    {
        await gameRepository.DeleteByKeyAsync(key);
        return NoContent();
    }
}
