using GameStore.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using GameStore.Application.Features.Platforms.Commands.CreatePlatform;
using GameStore.Application.Features.Platforms.Commands.UpdatePlatform;
using GameStore.Application.Features.Platforms.Queries.GetById;
using GameStore.Application.Features.Platforms.Queries.GetAll;
using GameStore.Application.Features.Games.Queries.GetByPlatformId;
using GameStore.Application.Features.Platforms.Commands.DeletePlatform;

namespace GameStore.WebAPI.Controllers
{
    [OutputCache]
    [Route("[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class PlatformsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PlatformsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreatePlatformCommand command)
        {
            var platformId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = platformId }, new { Id = platformId });
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PlatformResponseDTO), StatusCodes.Status200OK)]
        public async Task<ActionResult<PlatformResponseDTO>> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetPlatformByIdQuery(id));
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PlatformResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PlatformResponseDTO>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllPlatformsQuery());
            return Ok(result);
        }

        [HttpGet("{id:guid}/games")]
        [ProducesResponseType(typeof(IEnumerable<GameResponseDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<GameResponseDTO>>> GetGamesByPlatformId(Guid id)
        {
            var result = await _mediator.Send(new GetGamesByPlatformIdQuery(id));
            return Ok(result);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update([FromBody] UpdatePlatformCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeletePlatformCommand(id));
            return NoContent();
        }
    }
}
