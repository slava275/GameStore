using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.Repositories;

public interface IGameRepository : IBaseRepository<Game>
{
    Task<Game?> GetByKeyAsync(string key);
    Task<IEnumerable<string>> GetKeysByPrefixAsync(string prefix);
    Task<IEnumerable<Game>> GetByGenreIdAsync(Guid genreId);
    Task<IEnumerable<Game>> GetByPlatformIdAsync(Guid platformId);
    Task<Game?> GetByIdWithRelationsAsync(Guid id);

    Task AddGenreToGameAsync(Guid gameId, Guid genreId);
    Task RemoveGenreFromGameAsync(Guid gameId, Guid genreId);

    Task AddPlatformToGameAsync(Guid gameId, Guid platformId);
    Task RemovePlatformFromGameAsync(Guid gameId, Guid platformId);
}
