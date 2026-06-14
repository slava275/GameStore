using GameStore.Application.Interfaces.Services;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GameStore.Application.Services;

public class GameService : IGameService
{
    private readonly IUnitOfWork unitOfWork;

    public GameService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(Game game, IEnumerable<Guid>? genreIds, IEnumerable<Guid>? platformIds)
    {
        if (game.Id == Guid.Empty)
        {
            game.Id = Guid.NewGuid();
        }

        if (string.IsNullOrWhiteSpace(game.Key))
        {
            game.Key = await GenerateUniqueGameKeyAsync(game.Name);
        }

        await unitOfWork.GameRepository.AddAsync(game);

        if (genreIds != null)
        {
            foreach (var genreId in genreIds)
            {
                await unitOfWork.GameRepository.AddGenreToGameAsync(game.Id, genreId);
            }
        }

        if (platformIds != null)
        {
            foreach (var platformId in platformIds)
            {
                await unitOfWork.GameRepository.AddPlatformToGameAsync(game.Id, platformId);
            }
        }

        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteByKeyAsync(string key)
    {
        Game? game = await unitOfWork.GameRepository.GetByKeyAsync(key);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key '{key}' not found.");
        }

        unitOfWork.GameRepository.Delete(game);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<(byte[] FileContents, string FileName)> DownloadGameFileAsync(string key)
    {
        var game = await unitOfWork.GameRepository.GetByKeyAsync(key);
        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key '{key}' not found.");
        }

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        var jsonString = JsonSerializer.Serialize(game, options);

        var fileContents = Encoding.UTF8.GetBytes(jsonString);
        string fileName = $"_{game.Name}.txt";

        return (fileContents, fileName);
    }

    public async Task<IEnumerable<Game>> GetAllAsync()
    {
        return await unitOfWork.GameRepository.GetAllAsync();
    }

    public async Task<Game> GetByIdAsync(Guid id)
    {
        var game = await unitOfWork.GameRepository.GetByIdAsync(id);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with ID '{id}' not found.");
        }

        return game;
    }

    public async Task<Game> GetByKeyAsync(string key)
    {
        var game = await unitOfWork.GameRepository.GetByKeyAsync(key);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key '{key}' not found.");
        }

        return game;
    }

    public async Task<IEnumerable<Game>> GetGamesByGenreIdAsync(Guid genreId)
    {
        return await unitOfWork.GameRepository.GetByGenreIdAsync(genreId);
    }

    public async Task<IEnumerable<Game>> GetGamesByPlatformIdAsync(Guid platformId)
    {
        return await unitOfWork.GameRepository.GetByPlatformIdAsync(platformId);
    }

    public async Task UpdateAsync(Game game, IEnumerable<Guid>? genreIds, IEnumerable<Guid>? platformIds)
    {
        var existingGame = await unitOfWork.GameRepository.GetByIdAsync(game.Id);
        if (existingGame == null)
        {
            throw new EntityNotFoundException($"Game with ID '{game.Id}' not found.");
        }

        existingGame.Name = game.Name;
        existingGame.Description = game.Description;

        if (!string.IsNullOrWhiteSpace(game.Key) && game.Key != existingGame.Key)
        {
            existingGame.Key = game.Key;
        }

        unitOfWork.GameRepository.Update(existingGame);

        if (genreIds != null)
        {
            var currentGenres = await unitOfWork.GenreRepository.GetByGameKeyAsync(existingGame.Key);
            var currentGenreIds = currentGenres.Select(g => g.Id).ToList();
            var newGenreIds = genreIds.ToList();

            var genresToRemove = currentGenreIds.Except(newGenreIds).ToList();
            var genresToAdd = newGenreIds.Except(currentGenreIds).ToList();

            foreach (var genreId in genresToRemove)
            {
                await unitOfWork.GameRepository.RemoveGenreFromGameAsync(existingGame.Id, genreId);
            }

            foreach (var genreId in genresToAdd)
            {
                await unitOfWork.GameRepository.AddGenreToGameAsync(existingGame.Id, genreId);
            }
        }

        if (platformIds != null)
        {
            var currentPlatforms = await unitOfWork.PlatformRepository.GetByGameKeyAsync(existingGame.Key);
            var currentPlatformIds = currentPlatforms.Select(p => p.Id).ToList();
            var newPlatformIds = platformIds.ToList();

            var platformsToRemove = currentPlatformIds.Except(newPlatformIds).ToList();
            var platformsToAdd = newPlatformIds.Except(currentPlatformIds).ToList();

            foreach (var platformId in platformsToRemove)
            {
                await unitOfWork.GameRepository.RemovePlatformFromGameAsync(existingGame.Id, platformId);
            }

            foreach (var platformId in platformsToAdd)
            {
                await unitOfWork.GameRepository.AddPlatformToGameAsync(existingGame.Id, platformId);
            }
        }

        await unitOfWork.SaveChangesAsync();
    }

    private async Task<string> GenerateUniqueGameKeyAsync(string name)
    {
        // Remove all special characters, leave only letters, numbers, and replace spaces with hyphens
        var baseKey = Regex.Replace(name.ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');

        var existingKeys = await unitOfWork.GameRepository.GetKeysByPrefixAsync(baseKey);

        if (!existingKeys.Contains(baseKey))
        {
            return baseKey;
        }

        // If it exists, find the highest number after the hyphen and add 1
        var maxNumber = existingKeys
            .Select(k => k.Replace(baseKey + "-", ""))
            .Where(k => int.TryParse(k, out _)) // Take only those with numbers
            .Select(int.Parse)
            .DefaultIfEmpty(0)
            .Max();

        return $"{baseKey}-{maxNumber + 1}";
    }
}