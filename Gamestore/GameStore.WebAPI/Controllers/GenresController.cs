using GameStore.Application.DTOs;
using GameStore.Application.Features.Games.Queries.GetByGenreId;
using GameStore.Application.Features.Genres.Commands.CreateGenre;
using GameStore.Application.Features.Genres.Commands.DeleteGenre;
using GameStore.Application.Features.Genres.Commands.UpdateGenre;
using GameStore.Application.Features.Genres.Queries.GetAll;
using GameStore.Application.Features.Genres.Queries.GetById;
using GameStore.Application.Features.Genres.Queries.GetByParentId;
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
    public class GenresController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GenresController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateGenreCommand command)
        {
            var genreId = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = genreId }, new { Id = genreId });
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(GenreResponseDTO), StatusCodes.Status200OK)]
        public async Task<ActionResult<GenreResponseDTO>> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetGenreByIdQuery(id));
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<GenreResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GenreResponseDTO>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllGenresQuery());
            return Ok(result);
        }

        [HttpGet("{id:guid}/genres")]
        [ProducesResponseType(typeof(IEnumerable<GenreResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GenreResponseDTO>>> GetByParentId(Guid id)
        {
            var result = await _mediator.Send(new GetGenresByParentIdQuery(id));
            return Ok(result);
        }

        [HttpGet("{id:guid}/games")]
        [ProducesResponseType(typeof(IEnumerable<GameResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GameResponseDTO>>> GetGamesByGenreId(Guid id)
        {
            var result = await _mediator.Send(new GetGamesByGenreIdQuery(id));
            return Ok(result);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update([FromBody] UpdateGenreCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteGenreCommand(id));
            return NoContent();
        }
    }
}
