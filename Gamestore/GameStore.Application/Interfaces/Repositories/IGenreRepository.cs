using GameStore.Domain.Entities;

namespace GameStore.Application.Interfaces.Repositories;

public interface IGenreRepository : IBaseRepository<Genre>
{
    Task<IEnumerable<Genre>> GetByParentGenreIdAsync(Guid parentGenreId);

    Task<IEnumerable<Genre>> GetByGameKeyAsync(string gameKey);

    Task<Genre?> GetByNameAsync(string name);
}
