using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.DTOs.Platforms;

public record PlatformUpdateRequestDto(PlatformUpdateFieldsDto Platform);

public record PlatformUpdateFieldsDto(
    Guid Id,
    string Type
);
