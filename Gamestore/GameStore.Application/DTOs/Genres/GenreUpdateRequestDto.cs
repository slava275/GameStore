using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.DTOs.Genres;

public record GenreUpdateRequestDto(GenreUpdateFieldsDto Genre);

public record GenreUpdateFieldsDto(
    Guid Id,
    string Name,
    Guid? ParentGenreId
);
