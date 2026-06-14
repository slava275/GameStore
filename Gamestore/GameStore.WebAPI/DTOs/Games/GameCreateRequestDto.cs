using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.DTOs.Games;

public record GameCreateRequestDto(
        GameCreateFieldsDto Game,
        IEnumerable<Guid> Genres,
        IEnumerable<Guid> Platforms);

public record GameCreateFieldsDto(
    string Name,
    string? Key,
    string? Description);
