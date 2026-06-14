using System;
using System.Collections.Generic;
using GameStore.Domain.Entities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.Services;

public interface IGameService
{
    Task<Game> GetByKeyAsync(string key);
    Task<Game> GetByIdAsync(Guid id);
    Task<IEnumerable<Game>> GetAllAsync();
    Task<IEnumerable<Game>> GetGamesByPlatformIdAsync(Guid platformId);
    Task<IEnumerable<Game>> GetGamesByGenreIdAsync(Guid genreId);

    Task CreateAsync(Game game, IEnumerable<Guid>? genreIds, IEnumerable<Guid>? platformIds);
    Task UpdateAsync(Game game, IEnumerable<Guid>? genreIds, IEnumerable<Guid>? platformIds);

    Task DeleteByKeyAsync(string key);

    Task<(byte[] FileContents, string FileName)> DownloadGameFileAsync(string key);
}
