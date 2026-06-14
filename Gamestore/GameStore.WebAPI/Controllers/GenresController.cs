using AutoMapper;
using FluentValidation;
using GameStore.Application.Interfaces.Services;
using GameStore.Domain.Entities;
using GameStore.WebAPI.DTOs.Games;
using GameStore.WebAPI.DTOs.Genres;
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
    private readonly IMapper mapper;

    public GenresController(IGenreService genreService, IMapper mapper)
    {
        this.genreService = genreService;
        this.mapper = mapper;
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

        var genre = mapper.Map<Genre>(requestDto.Genre);

        await genreService.CreateAsync(genre);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GenreResponseDto>> GetById(Guid id)
    {
        var genreEntity = await genreService.GetByIdAsync(id);

        var genreDto = mapper.Map<GenreResponseDto>(genreEntity);
        return Ok(genreDto);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GenreResponseDto>>> GetAll()
    {
        var genreEntities = await genreService.GetAllAsync();

        var genreDtos = mapper.Map<IEnumerable<GenreResponseDto>>(genreEntities);
        return Ok(genreDtos);
    }

    [HttpGet("{id}/genres")]
    public async Task<ActionResult<IEnumerable<GenreResponseDto>>> GetByParentId(Guid id)
    {
        var genreEntities = await genreService.GetByParentIdAsync(id);

        var genreDtos = mapper.Map<IEnumerable<GenreResponseDto>>(genreEntities);
        return Ok(genreDtos);
    }

    [HttpGet("{id}/games")]
    public async Task<ActionResult<IEnumerable<GameResponseDto>>> GetGamesByGenreId(Guid id,
        [FromServices] IGameService gameService)
    {
        var gameEntities = await gameService.GetGamesByGenreIdAsync(id);

        var gameDtos = mapper.Map<IEnumerable<GameResponseDto>>(gameEntities);
        return Ok(gameDtos);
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

        var genre = mapper.Map<Genre>(requestDto.Genre);

        await genreService.UpdateAsync(genre);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await genreService.DeleteByIdAsync(id);
        return NoContent();
    }
}
