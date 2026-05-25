using GameStore.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.UnitOfWork;

public interface IUnitOfWork
{
    IGameRepository GameRepository { get; }

    IGenreRepository GenreRepository { get; }

    IPlatformRepository PlatformRepository { get; }

    Task SaveChangesAsync();
}
