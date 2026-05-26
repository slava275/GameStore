using AutoMapper;
using GameStore.Application.DTOs.Games;
using GameStore.Application.Interfaces.Services;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GameStore.Application.Services;

public class GameService : IGameService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GameService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task CreateAsync(GameCreateRequestDto requestDto)
    {
        Game game = mapper.Map<Game>(requestDto.Game);

        game.Id = Guid.NewGuid();

        if (string.IsNullOrWhiteSpace(game.Key))
        {
            game.Key = await GenerateUniqueGameKeyAsync(game.Name);
        }

        await unitOfWork.GameRepository.AddAsync(game);

        if (requestDto.Genres != null)
        {
            foreach (var genreId in requestDto.Genres)
            {
                await unitOfWork.GameRepository.AddGenreToGameAsync(game.Id, genreId);
            }
        }

        if (requestDto.Platforms != null)
        {
            foreach (var platformId in requestDto.Platforms)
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

        var gameDto = mapper.Map<GameResponseDto>(game);
        var jsonString = JsonSerializer.Serialize(gameDto, new JsonSerializerOptions { WriteIndented = true });

        var fileContents = Encoding.UTF8.GetBytes(jsonString);

        string timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
        string fileName = $"{game.Name}_{timestamp}.txt";

        return (fileContents, fileName);
    }

    public async Task<IEnumerable<GameResponseDto>> GetAllAsync()
    {
        var games = await unitOfWork.GameRepository.GetAllAsync();

        return mapper.Map<IEnumerable<GameResponseDto>>(games);
    }

    public async Task<GameResponseDto> GetByIdAsync(Guid id)
    {
        var game = await unitOfWork.GameRepository.GetByIdAsync(id);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with ID '{id}' not found.");
        }

        return mapper.Map<GameResponseDto>(game);
    }

    public async Task<GameResponseDto> GetByKeyAsync(string key)
    {
        var game = await unitOfWork.GameRepository.GetByKeyAsync(key);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key '{key}' not found.");
        }

        return mapper.Map<GameResponseDto>(game);
    }

    public async Task<IEnumerable<GameResponseDto>> GetGamesByGenreIdAsync(Guid genreId)
    {
        var games = await unitOfWork.GameRepository.GetByGenreIdAsync(genreId);
        return mapper.Map<IEnumerable<GameResponseDto>>(games);
    }

    public async Task<IEnumerable<GameResponseDto>> GetGamesByPlatformIdAsync(Guid platformId)
    {
        var games = await unitOfWork.GameRepository.GetByPlatformIdAsync(platformId);
        return mapper.Map<IEnumerable<GameResponseDto>>(games);
    }

    public async Task UpdateAsync(GameUpdateRequestDto requestDto)
    {
        var game = await unitOfWork.GameRepository.GetByIdAsync(requestDto.Game.Id);
        if (game == null)
        {
            throw new EntityNotFoundException($"Game with ID '{requestDto.Game.Id}' not found.");
        }

        var currentGenres = await unitOfWork.GenreRepository.GetByGameKeyAsync(game.Key);
        var currentGenreIds = currentGenres.Select(g => g.Id).ToList();

        var currentPlatforms = await unitOfWork.PlatformRepository.GetByGameKeyAsync(game.Key);
        var currentPlatformIds = currentPlatforms.Select(p => p.Id).ToList();

        mapper.Map(requestDto.Game, game);
        unitOfWork.GameRepository.Update(game);

        // Оновлення Жанрів
        if (requestDto.Genres != null)
        {
            var newGenreIds = requestDto.Genres.ToList();

            var genresToRemove = currentGenreIds.Except(newGenreIds).ToList();
            var genresToAdd = newGenreIds.Except(currentGenreIds).ToList();

            foreach (var genreId in genresToRemove)
            {
                await unitOfWork.GameRepository.RemoveGenreFromGameAsync(game.Id, genreId);
            }

            foreach (var genreId in genresToAdd)
            {
                await unitOfWork.GameRepository.AddGenreToGameAsync(game.Id, genreId);
            }
        }

        // Оновлення Платформ
        if (requestDto.Platforms != null)
        {
            var newPlatformIds = requestDto.Platforms.ToList();

            var platformsToRemove = currentPlatformIds.Except(newPlatformIds).ToList();
            var platformsToAdd = newPlatformIds.Except(currentPlatformIds).ToList();

            foreach (var platformId in platformsToRemove)
            {
                await unitOfWork.GameRepository.RemovePlatformFromGameAsync(game.Id, platformId);
            }

            foreach (var platformId in platformsToAdd)
            {
                await unitOfWork.GameRepository.AddPlatformToGameAsync(game.Id, platformId);
            }
        }

        await unitOfWork.SaveChangesAsync();
    }

    private async Task<string> GenerateUniqueGameKeyAsync(string name)
    {
        // Видаляємо всі спецсимволи, залишаємо лише літери, цифри та замінюємо пробіли на дефіси
        var baseKey = Regex.Replace(name.ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');

        var existingKeys = await unitOfWork.GameRepository.GetKeysByPrefixAsync(baseKey);

        if (!existingKeys.Contains(baseKey))
        {
            return baseKey;
        }

        // Якщо є, шукаємо найбільше число після дефісу і додаємо 1
        var maxNumber = existingKeys
            .Select(k => k.Replace(baseKey + "-", ""))
            .Where(k => int.TryParse(k, out _)) // Беремо тільки ті, де є цифри
            .Select(int.Parse)
            .DefaultIfEmpty(0)
            .Max();

        return $"{baseKey}-{maxNumber + 1}";
    }
}
