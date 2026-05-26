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

public class PlatformRepository : IPlatformRepository
{
    private readonly GameStoreDbContext context;

    public PlatformRepository(GameStoreDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(Platform entity)
    {
        await context.Platforms.AddAsync(entity);
    }

    public void Delete(Platform entity)
    {
        context.Platforms.Remove(entity);
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        Platform? platform = await context.Platforms.FirstOrDefaultAsync(p => p.Id == id);

        if (platform == null)
        {
            throw new EntityNotFoundException($"Platform with id {id} not found.");
        }

        Delete(platform);
    }

    public async Task<IEnumerable<Platform>> GetAllAsync()
    {
        return await context.Platforms
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Platform?> GetByIdAsync(Guid id)
    {
        Platform? platform = await context.Platforms.FirstOrDefaultAsync(p => p.Id == id);

        if (platform == null)
        {
            throw new EntityNotFoundException($"Platform with id {id} not found.");
        }

        return platform;
    }

    public async Task<IEnumerable<Platform>> GetByGameKeyAsync(string gameKey)
    {
        return await context.Games
            .AsNoTracking()
            .Where(g => g.Key == gameKey)
            .Join(context.GamePlatforms,
                  g => g.Id,
                  gp => gp.GameId,
                  (g, gp) => gp)
            .Join(context.Platforms,
                  gp => gp.PlatformId,
                  platform => platform.Id,
                  (gp, platform) => platform)
            .ToListAsync();
    }

    public void Update(Platform entity)
    {
        context.Platforms.Update(entity);
    }
}
