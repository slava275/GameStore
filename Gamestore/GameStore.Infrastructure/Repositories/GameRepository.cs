using GameStore.Application.Interfaces.Repositories;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using GameStore.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    private readonly GameStoreDbContext context;

    public GameRepository(GameStoreDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(Game entity)
    {
        await context.Games.AddAsync(entity);
    }

    public void Delete(Game entity)
    {
        context.Games.Remove(entity);
    }

    public async Task<IEnumerable<Game>> GetAllAsync()
    {
        return await context.Games
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Game?> GetByIdWithRelationsAsync(Guid id)
    {
        return await context.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<IEnumerable<Game>> GetByGenreIdAsync(Guid genreId)
    {
        return await context.GameGenres
            .AsNoTracking()
            .Where(gg => gg.GenreId == genreId)
            .Select(gg => gg.Game)
            .ToListAsync();
    }

    public async Task<Game?> GetByIdAsync(Guid id)
    {
        Game? game = await context.Games.FirstOrDefaultAsync(g => g.Id == id);

        return game;
    }

    public async Task<Game?> GetByKeyAsync(string key)
    {
        Game? game = await context.Games.FirstOrDefaultAsync(g => g.Key == key);

        return game;
    }

    public async Task<IEnumerable<Game>> GetByPlatformIdAsync(Guid platformId)
    {
        return await context.GamePlatforms
            .AsNoTracking()
            .Where(gp => gp.PlatformId == platformId)
            .Select(gp => gp.Game)
            .ToListAsync();
    }

    public async Task<IEnumerable<string>> GetKeysByPrefixAsync(string prefix)
    {
        return await context.Games
            .AsNoTracking()
            .Where(g => g.Key.StartsWith(prefix))
            .Select(g => g.Key)
            .ToListAsync();
    }

    public void Update(Game entity)
    {
        context.Games.Update(entity);
    }

    public async Task<int> GetTotalGamesCountAsync()
    {
        return await context.Games.CountAsync();
    }
}
