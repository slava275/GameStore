using GameStore.Domain.Entities;

namespace GameStore.Application.Interfaces.Repositories;

public interface IPlatformRepository : IBaseRepository<Platform>
{
    Task<IEnumerable<Platform>> GetByGameKeyAsync(string gameKey);

    Task<Platform?> GetByTypeAsync(string type);
}