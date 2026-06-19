using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Queries;

public record GenreResponse(
    Guid Id,
    string Name,
    Guid? ParentGenreId = null
);
