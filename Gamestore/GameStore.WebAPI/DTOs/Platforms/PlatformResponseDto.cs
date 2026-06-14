using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.DTOs.Platforms;

public record PlatformResponseDto(
    Guid Id,
    string Type
);
