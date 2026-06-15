using GameStore.Application.DTOs;
using GameStore.Application.Features.Games.Commands;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Application.Features.Platforms.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameStore.WebAPI.Controllers;

[OutputCache]
[Route("[controller]")]
[ApiController]
public class GamesController : ControllerBase
{
    private readonly IMediator _mediator;

    public GamesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateGameCommand command)
    {
        var gameId = await _mediator.Send(command);

        return StatusCode(StatusCodes.Status201Created, new { Id = gameId });
    }

    [HttpGet("{key}")]
    [ProducesResponseType(typeof(GameResponseDTO), StatusCodes.Status200OK)]
    public async Task<ActionResult<GameResponseDTO>> GetByKey(string key)
    {
        var result = await _mediator.Send(new GetGameByKeyQuery(key));
        return Ok(result);
    }

    [HttpGet("{key}/file")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DownloadFile(string key)
    {
        var (fileContents, fileName) = await _mediator.Send(new DownloadGameFileQuery(key));
        return File(fileContents, "application/octet-stream", fileName);
    }

    [HttpGet("find/{id:guid}")]
    [ProducesResponseType(typeof(GameResponseDTO), StatusCodes.Status200OK)]
    public async Task<ActionResult<GameResponseDTO>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetGameByIdQuery(id));
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GameResponseDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<GameResponseDTO>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllGamesQuery());
        return Ok(result);
    }

    [HttpGet("{key}/genres")]
    [ProducesResponseType(typeof(IEnumerable<GenreResponseDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<GenreResponseDTO>>> GetGenresByGameKey(string key)
    {
        var result = await _mediator.Send(new GetGenresByGameKeyQuery(key));
        return Ok(result);
    }

    [HttpGet("{key}/platforms")]
    [ProducesResponseType(typeof(IEnumerable<PlatformResponseDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PlatformResponseDTO  >>> GetPlatformsByGameKey(string key)
    {
        var result = await _mediator.Send(new GetPlatformsByGameKeyQuery(key));
        return Ok(result);
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update([FromBody] UpdateGameCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{key}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(string key)
    {
        await _mediator.Send(new DeleteGameCommand(key));
        return NoContent();
    }
}