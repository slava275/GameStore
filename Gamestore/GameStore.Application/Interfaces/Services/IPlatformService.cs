using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.Services;

public interface IPlatformService
{
    Task<Platform> GetByIdAsync(Guid id);
    Task<IEnumerable<Platform>> GetAllAsync();
    Task<IEnumerable<Platform>> GetByGameKeyAsync(string gameKey);

    Task CreateAsync(Platform platform);
    Task UpdateAsync(Platform platform);

    Task DeleteByIdAsync(Guid id);
}
