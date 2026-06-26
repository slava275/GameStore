using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Commands.CreateGame;

public record CreateGameCommand(
        GameCreateFields Game,
        IEnumerable<Guid> Genres,
        IEnumerable<Guid> Platforms) : IRequest<Guid>;

public record GameCreateFields(
    string Name,
    string? Key,
    string? Description);
