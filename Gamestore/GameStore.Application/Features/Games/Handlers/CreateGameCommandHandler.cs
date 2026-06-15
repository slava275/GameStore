using AutoMapper;
using GameStore.Application.Features.Games.Commands;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Handlers;

public class CreateGameCommandHandler : IRequestHandler<CreateGameCommand, Guid>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public CreateGameCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Guid> Handle(CreateGameCommand request, CancellationToken cancellationToken)
    {
        var gameEntity = mapper.Map<Game>(request.Game);

        if (string.IsNullOrWhiteSpace(request.Game.Key))
        {
            gameEntity.Key = await GenerateUniqueGameKeyAsync(request.Game.Name);
        }

        if (request.Genres != null)
        {
            gameEntity.GameGenres = request.Genres
                .Select(genreId => new GameGenre { GameId = gameEntity.Id, GenreId = genreId })
                .ToList();
        }

        if (request.Platforms != null)
        {
            gameEntity.GamePlatforms = request.Platforms
                .Select(platformId => new GamePlatform { GameId = gameEntity.Id, PlatformId = platformId })
                .ToList();
        }

        await unitOfWork.GameRepository.AddAsync(gameEntity);
        await unitOfWork.SaveChangesAsync();

        return gameEntity.Id;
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
