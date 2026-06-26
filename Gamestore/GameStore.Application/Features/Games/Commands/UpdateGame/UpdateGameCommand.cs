using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Commands.UpdateGame;

public record UpdateGameCommand(
        GameUpdateFields Game,
        IEnumerable<Guid> Genres,
        IEnumerable<Guid> Platforms) : IRequest;

public record GameUpdateFields(
    Guid Id,
    string Name,
    string Key,
    string? Description);
