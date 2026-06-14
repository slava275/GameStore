using GameStore.Application.Interfaces.Services;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameStore.Application.Services;

public class PlatformService : IPlatformService
{
    private readonly IUnitOfWork unitOfWork;

    public PlatformService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(Platform platform)
    {
        var existingPlatform = await unitOfWork.PlatformRepository.GetByTypeAsync(platform.Type);
        if (existingPlatform != null)
        {
            throw new RecordAlreadyExistsException("Platform with the same type already exists.");
        }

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
        if (gamesUsingPlatform != null && gamesUsingPlatform.Any())
        {
            throw new EntityInUseException($"Cannot delete platform with id {id} because it is associated with existing games.");
        }

        unitOfWork.PlatformRepository.Delete(platform);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Platform>> GetAllAsync()
    {
        return await unitOfWork.PlatformRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Platform>> GetByGameKeyAsync(string gameKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameKey);

        return await unitOfWork.PlatformRepository.GetByGameKeyAsync(gameKey);
    }

    public async Task<Platform> GetByIdAsync(Guid id)
    {
        var platform = await unitOfWork.PlatformRepository.GetByIdAsync(id);

        if (platform == null)
        {
            throw new EntityNotFoundException($"Platform with id {id} not found.");
        }

        return platform;
    }

    public async Task UpdateAsync(Platform platform)
    {
        var existingPlatform = await unitOfWork.PlatformRepository.GetByIdAsync(platform.Id);
        if (existingPlatform == null)
        {
            throw new EntityNotFoundException($"Platform with id {platform.Id} not found.");
        }

        var existingRecord = await unitOfWork.PlatformRepository.GetByTypeAsync(platform.Type);
        if (existingRecord != null && existingRecord.Id != platform.Id)
        {
            throw new RecordAlreadyExistsException("Platform with the same type already exists.");
        }

        existingPlatform.Type = platform.Type;

        unitOfWork.PlatformRepository.Update(existingPlatform);
        await unitOfWork.SaveChangesAsync();
    }
}