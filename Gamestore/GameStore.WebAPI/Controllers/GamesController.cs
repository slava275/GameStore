using GameStore.Application.DTOs;
using GameStore.Application.Features.Games.Commands.CreateGame;
using GameStore.Application.Features.Games.Commands.DeleteGame;
using GameStore.Application.Features.Games.Commands.UpdateGame;
using GameStore.Application.Features.Games.Queries.DownloadFile;
using GameStore.Application.Features.Games.Queries.GetAllGames;
using GameStore.Application.Features.Games.Queries.GetById;
using GameStore.Application.Features.Games.Queries.GetByKey;
using GameStore.Application.Features.Genres.Queries.GetByGameKey;
using GameStore.Application.Features.Platforms.Queries.GetByGameKey;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GameStore.WebAPI.Controllers
{
    [OutputCache]
    [Route("[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class GamesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GamesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateGameCommand command)
        {
            var gameId = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = gameId }, new { Id = gameId });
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
        public async Task<ActionResult<IEnumerable<PlatformResponseDTO>>> GetPlatformsByGameKey(string key)
        {
            var result = await _mediator.Send(new GetPlatformsByGameKeyQuery(key));
            return Ok(result);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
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
}