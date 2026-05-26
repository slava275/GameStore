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

    public async Task DeleteByIdAsync(Guid id)
    {
        var entity = await context.Games.FindAsync(id);
        if (entity == null)
        {
            throw new EntityNotFoundException($"Game with id {id} not found.");
        }
        
        Delete(entity);
    }

    public async Task<IEnumerable<Game>> GetAllAsync()
    {
        return await context.Games
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Game>> GetByGenreIdAsync(Guid genreId)
    {
        return await context.GameGenres
            .AsNoTracking()
            .Where(gg => gg.GenreId == genreId)
            .Join(context.Games,
                 gg => gg.GameId,
                 game => game.Id,
                 (gg, game) => game)
            .ToListAsync();
    }

    public async Task<Game> GetByIdAsync(Guid id)
    {
        Game? game = await context.Games.FirstOrDefaultAsync(g => g.Id == id);
        if (game == null)
        {
            throw new EntityNotFoundException($"Game with id {id} not found.");
        }

        return game;
    }

    public async Task<Game> GetByKeyAsync(string key)
    {
        Game? game = await context.Games.FirstOrDefaultAsync(g => g.Key == key);
        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key {key} not found.");
        }

        return game;
    }

    public async Task<IEnumerable<Game>> GetByPlatformIdAsync(Guid platformId)
    {
        return await context.GamePlatforms
            .AsNoTracking()
            .Where(gp => gp.PlatformId == platformId)
            .Join(context.Games,
                 gp => gp.GameId,
                 game => game.Id,
                 (gp, game) => game)
            .ToListAsync();
    }

    public void Update(Game entity)
    {
        context.Games.Update(entity);
    }
}
