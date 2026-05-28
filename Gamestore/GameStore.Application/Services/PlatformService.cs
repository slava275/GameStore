using AutoMapper;
using GameStore.Application.DTOs.Platforms;
using GameStore.Application.Interfaces.Services;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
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
        var existingPlatform = await unitOfWork.PlatformRepository.GetByTypeAsync(requestDto.Platform.Type);
        if (existingPlatform != null)
        {
            throw new RecordAlreadyExistsException("Platform with the same type already exists.");
        }

        Platform platform = mapper.Map<Platform>(requestDto.Platform);

        await unitOfWork.PlatformRepository.AddAsync(platform);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var platform = await unitOfWork.PlatformRepository.GetByIdAsync(id);

        if (platform == null)
        {
            throw new EntityNotFoundException($"Platform with id {id} not found.");
        }

        var gamesUsingPlatform = await unitOfWork.GameRepository.GetByPlatformIdAsync(id);
        if (gamesUsingPlatform != null)
        {
            throw new EntityInUseException($"Cannot delete platform with id {id} because it is associated with existing games.");
        }

        unitOfWork.PlatformRepository.Delete(platform);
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

        if (platform == null)
        {
            throw new EntityNotFoundException($"Platform with id {id} not found.");
        }

        return mapper.Map<PlatformResponseDto>(platform);
    }

    public async Task UpdateAsync(PlatformUpdateRequestDto requestDto)
    {
        var existingPlatform = await unitOfWork.PlatformRepository.GetByIdAsync(requestDto.Platform.Id);
        if (existingPlatform == null)
        {
            throw new EntityNotFoundException($"Platform with id {requestDto.Platform.Id} not found.");
        }

        var existingRecord = await unitOfWork.PlatformRepository.GetByTypeAsync(requestDto.Platform.Type);
        if (existingRecord != null && existingRecord.Id != requestDto.Platform.Id)
        {
            throw new RecordAlreadyExistsException("Platform with the same type already exists.");
        }

        mapper.Map(requestDto.Platform, existingPlatform);

        unitOfWork.PlatformRepository.Update(existingPlatform);
        await unitOfWork.SaveChangesAsync();
    }
}
