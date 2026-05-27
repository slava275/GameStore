using FluentValidation;
using GameStore.Application.DTOs.Genres;
using GameStore.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebAPI.Controllers
{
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
    }
}
