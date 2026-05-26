using GameStore.Application.DTOs.Games;
using GameStore.Application.DTOs.Genres;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.Services;

public interface IGenreService
{
    Task<GenreResponseDto> GetByIdAsync(Guid id);
    Task<IEnumerable<GenreResponseDto>> GetAllAsync();
    Task<IEnumerable<GenreResponseDto>> GetByGameKeyAsync(string gameKey);
    Task<IEnumerable<GenreResponseDto>> GetByParentIdAsync(Guid parentId);

    Task CreateAsync(GenreCreateRequestDto requestDto);
    Task UpdateAsync(GenreUpdateRequestDto requestDto);

    Task DeleteByIdAsync(Guid id);
}
