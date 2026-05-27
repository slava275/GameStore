using FluentValidation;
using GameStore.Application.DTOs.Games;
using GameStore.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebAPI.Controllers;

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
}
