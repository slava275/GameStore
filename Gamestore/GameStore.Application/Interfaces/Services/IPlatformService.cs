using GameStore.Application.DTOs.Platforms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Interfaces.Services;

public interface IPlatformService
{
    Task<PlatformResponseDto> GetByIdAsync(Guid id);
    Task<IEnumerable<PlatformResponseDto>> GetAllAsync();
    Task<IEnumerable<PlatformResponseDto>> GetByGameKeyAsync(string gameKey);4

    Task CreateAsync(PlatformCreateRequestDto requestDto);
    Task UpdateAsync(PlatformUpdateRequestDto requestDto);

    Task DeleteByIdAsync(Guid id);
}
