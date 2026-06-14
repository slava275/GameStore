using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.Services;

public interface IGenreService
{
    Task<Genre> GetByIdAsync(Guid id);
    Task<IEnumerable<Genre>> GetAllAsync();
    Task<IEnumerable<Genre>> GetByGameKeyAsync(string gameKey);
    Task<IEnumerable<Genre>> GetByParentIdAsync(Guid parentId);

    Task CreateAsync(Genre genre);
    Task UpdateAsync(Genre genre);

    Task DeleteByIdAsync(Guid id);
}
