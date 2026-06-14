using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.DTOs.Genres;

public record GenreCreateRequestDto(GenreCreateFieldsDto Genre);

public record GenreCreateFieldsDto(
    string Name,
    Guid? ParentGenreId
);
