using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Commands.CreateGenre;

public record CreateGenreCommand(GenreCreateFields Genre) : IRequest<Guid>;

public record GenreCreateFields(
    string Name,
    Guid? ParentGenreId
);
