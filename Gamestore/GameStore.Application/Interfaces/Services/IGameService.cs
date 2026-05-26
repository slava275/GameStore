using GameStore.Application.DTOs.Games;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.Services;

public interface IGameService
{
    Task<GameResponseDto> GetByKeyAsync(string key);
    Task<GameResponseDto> GetByIdAsync(Guid id);
    Task<IEnumerable<GameResponseDto>> GetAllAsync();
    Task<IEnumerable<GameResponseDto>> GetGamesByPlatformIdAsync(Guid platformId);
    Task<IEnumerable<GameResponseDto>> GetGamesByGenreIdAsync(Guid genreId);

    Task CreateAsync(GameCreateRequestDto requestDto);
    Task UpdateAsync(GameUpdateRequestDto requestDto);

    Task DeleteByKeyAsync(string key);

    Task<(byte[] FileContents, string FileName)> DownloadGameFileAsync(string key);
}
