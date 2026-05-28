using FluentValidation;
using GameStore.Application.DTOs.Games;
using GameStore.Application.DTOs.Genres;
using GameStore.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameStore.WebAPI.Controllers;

[OutputCache]
[Route("[controller]")]
[ApiController]
public class GenresController : ControllerBase
{
    private readonly IGenreService genreService;
    public GenresController(IGenreService genreService)
    {
        this.genreService = genreService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(GenreCreateRequestDto requestDto,
        [FromServices] IValidator<GenreCreateRequestDto> validator)
    {
        var validationResult = await validator.ValidateAsync(requestDto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        await genreService.CreateAsync(requestDto);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GenreResponseDto>> GetById(Guid id)
    {
        var genre = await genreService.GetByIdAsync(id);
        return Ok(genre);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GenreResponseDto>>> GetAll()
    {
        var genres = await genreService.GetAllAsync();
        return Ok(genres);
    }

    [HttpGet("{id}/genres")]
    public async Task<ActionResult<IEnumerable<GenreResponseDto>>> GetByParentId(Guid id)
    {
        var genres = await genreService.GetByParentIdAsync(id);
        return Ok(genres);
    }

    [HttpGet("{id}/games")]
    public async Task<ActionResult<IEnumerable<GameResponseDto>>> GetGamesByGenreId(Guid id,
        [FromServices] IGameService gameService)
    {
        var games = await gameService.GetGamesByGenreIdAsync(id);
        return Ok(games);
    }

    [HttpPut]
    public async Task<IActionResult> Update(GenreUpdateRequestDto requestDto,
        [FromServices] IValidator<GenreUpdateRequestDto> validator)
    {
        var validationResult = await validator.ValidateAsync(requestDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        await genreService.UpdateAsync(requestDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await genreService.DeleteByIdAsync(id);
        return NoContent();
    }
}
