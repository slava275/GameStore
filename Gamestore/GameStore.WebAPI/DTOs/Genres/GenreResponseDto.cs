using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.DTOs.Genres;

public record GenreResponseDto(
    Guid Id,
    string Name,
    Guid? ParentGenreId = null
);
