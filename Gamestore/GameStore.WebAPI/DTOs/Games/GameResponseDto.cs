using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.DTOs.Games;

public record GameResponseDto(
    Guid Id,
    string Name,
    string Key,
    string? Description
);
