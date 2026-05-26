using AutoMapper;
using GameStore.Application.DTOs.Platforms;
using GameStore.Application.Interfaces.Services;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Services;

public class PlatformService : IPlatformService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public PlatformService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task CreateAsync(PlatformCreateRequestDto requestDto)
    {
        Platform platform = mapper.Map<Platform>(requestDto.Platform);

        await unitOfWork.PlatformRepository.AddAsync(platform);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        await unitOfWork.PlatformRepository.DeleteByIdAsync(id);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<PlatformResponseDto>> GetAllAsync()
    {
        var platforms = await unitOfWork.PlatformRepository.GetAllAsync();

        return mapper.Map<IEnumerable<PlatformResponseDto>>(platforms);
    }

    public async Task<IEnumerable<PlatformResponseDto>> GetByGameKeyAsync(string gameKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameKey);

        var platforms = await unitOfWork.PlatformRepository.GetByGameKeyAsync(gameKey);
        return mapper.Map<IEnumerable<PlatformResponseDto>>(platforms);
    }

    public async Task<PlatformResponseDto> GetByIdAsync(Guid id)
    {
        var platform = await unitOfWork.PlatformRepository.GetByIdAsync(id);

        return mapper.Map<PlatformResponseDto>(platform);
    }

    public async Task UpdateAsync(PlatformUpdateRequestDto requestDto)
    {
        Platform platform = mapper.Map<Platform>(requestDto.Platform);

        unitOfWork.PlatformRepository.Update(platform);
        await unitOfWork.SaveChangesAsync();
    }
}
