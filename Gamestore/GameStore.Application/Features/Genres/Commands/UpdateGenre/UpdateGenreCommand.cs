using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Commands.UpdateGenre;

public record UpdateGenreCommand(GenreUpdateFields Genre) : IRequest;

public record GenreUpdateFields(
    Guid Id,
    string Name,
    Guid? ParentGenreId
);
