using GameStore.Application.Interfaces.Repositories;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Infrastructure.Context;
using GameStore.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly GameStoreDbContext context;

    private IGameRepository gameRepository;
    private IGenreRepository genreRepository;
    private IPlatformRepository platformRepository;

    public UnitOfWork(GameStoreDbContext context)
    {
        this.context = context;
    }

    public IGameRepository GameRepository => gameRepository ??= new GameRepository(context);

    public IGenreRepository GenreRepository => genreRepository ??= new GenreRepository(context);

    public IPlatformRepository PlatformRepository => platformRepository ??= new PlatformRepository(context);

    public async Task SaveChangesAsync()
    {
        await this.context.SaveChangesAsync();
    }
}
