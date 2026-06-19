using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Queries;

public record GameResponse(
    Guid Id,
    string Name,
    string Key,
    string? Description
);
