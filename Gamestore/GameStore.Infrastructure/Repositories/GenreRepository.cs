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

public class GenreRepository : IGenreRepository
{
    private readonly GameStoreDbContext context;

    public GenreRepository(GameStoreDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(Genre entity)
    {
        await context.Genres.AddAsync(entity);
    }

    public void Delete(Genre entity)
    {
        context.Genres.Remove(entity);
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        Genre? genre = await context.Genres.FirstOrDefaultAsync(g => g.Id == id);

        if (genre == null)
        {
            throw new EntityNotFoundException($"Genre with id {id} not found.");
        }

        Delete(genre);
    }

    public async Task<IEnumerable<Genre>> GetAllAsync()
    {
        return await context.Genres
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Genre?> GetByIdAsync(Guid id)
    {
        Genre? genre = await context.Genres.FirstOrDefaultAsync(g => g.Id == id);

        if (genre == null)
        {
            throw new EntityNotFoundException($"Genre with id {id} not found.");
        }

        return genre;
    }

    public async Task<IEnumerable<Genre>> GetByParentGenreIdAsync(Guid parentGenreId)
    {
        return await context.Genres
            .AsNoTracking()
            .Where(g => g.ParentGenreId == parentGenreId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Genre>> GetByGameKeyAsync(string gameKey)
    {
        return await context.Games
            .AsNoTracking()
            .Where(g => g.Key == gameKey)
            .Join(context.GameGenres,
                  g => g.Id,
                  gg => gg.GameId,
                  (g, gg) => gg)
            .Join(context.Genres,
                  gg => gg.GenreId,
                  genre => genre.Id,
                  (gg, genre) => genre)
            .ToListAsync();
    }

    public void Update(Genre entity)
    {
        context.Genres.Update(entity);
    }
}
