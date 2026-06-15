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

    public async Task AddGenreToGameAsync(Guid gameId, Guid genreId)
    {
        GameGenre gameGenre = new GameGenre
        {
            GameId = gameId,
            GenreId = genreId
        };

        await context.GameGenres.AddAsync(gameGenre);
    }

    public async Task AddPlatformToGameAsync(Guid gameId, Guid platformId)
    {
        GamePlatform gamePlatform = new GamePlatform
        {
            GameId = gameId,
            PlatformId = platformId
        };

        await context.GamePlatforms.AddAsync(gamePlatform);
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

    public async Task RemoveGenreFromGameAsync(Guid gameId, Guid genreId)
    {
        var gameGenre = await context.GameGenres
            .FirstOrDefaultAsync(gg => gg.GameId == gameId && gg.GenreId == genreId);
        if (gameGenre != null)
        {
            context.GameGenres.Remove(gameGenre);
        }
    }

    public async Task RemovePlatformFromGameAsync(Guid gameId, Guid platformId)
    {
        var gamePlatform = await context.GamePlatforms
            .FirstOrDefaultAsync(gp => gp.GameId == gameId && gp.PlatformId == platformId);
        if (gamePlatform != null)
        {
            context.GamePlatforms.Remove(gamePlatform);
        }
    }

    public void Update(Game entity)
    {
        context.Games.Update(entity);
    }
}
