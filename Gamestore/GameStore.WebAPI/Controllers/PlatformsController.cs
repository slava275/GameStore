using GameStore.Application.Features.Platforms.Commands;
using GameStore.Application.Features.Platforms.Queries;
using GameStore.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using GameStore.Application.Features.Games.Queries;

namespace GameStore.WebAPI.Controllers;

[OutputCache]
[Route("[controller]")]
[ApiController]
public class PlatformsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlatformsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlatformCommand command)
    {
        var platformId = await _mediator.Send(command);

        return StatusCode(StatusCodes.Status201Created, new { Id = platformId });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PlatformResponseDTO>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetPlatformByIdQuery(id));
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlatformResponseDTO>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllPlatformsQuery());
        return Ok(result);
    }

    [HttpGet("{id:guid}/games")]
    public async Task<ActionResult<IEnumerable<GameResponseDTO>>> GetGamesByPlatformId(Guid id)
    {
        var result = await _mediator.Send(new GetGamesByPlatformIdQuery(id));
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdatePlatformCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeletePlatformCommand(id));
        return NoContent();
    }
}