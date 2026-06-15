using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.DTOs;

public record GenreResponseDTO(
    Guid Id,
    string Name,
    Guid? ParentGenreId = null
);
