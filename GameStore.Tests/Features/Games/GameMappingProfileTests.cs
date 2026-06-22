using AutoMapper;
using GameStore.Application.Features.Games;
using GameStore.Application.Features.Games.Commands.CreateGame;
using GameStore.Application.Features.Games.Queries;
using GameStore.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace GameStore.Tests.Features.Games;

public class GameMappingTests
{
    private readonly IMapper _mapper;

    public GameMappingTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<GameMappingProfile>();
        }, NullLoggerFactory.Instance);

        _mapper = configuration.CreateMapper();
    }

    [Fact]
    public void Map_GameToGameResponse_MapsAllFieldsCorrectly()
    {
        var gameId = Guid.NewGuid();
        var game = new Game
        {
            Id = gameId,
            Name = "The Witcher 3",
            Key = "witcher-3",
            Description = "Geralt's adventure"
        };
        var expectedResponse = new GameResponse(gameId, "The Witcher 3", "witcher-3", "Geralt's adventure");

        var result = _mapper.Map<GameResponse>(game);

        Assert.Equal(expectedResponse, result);
    }

    [Fact]
    public void Map_GameCreateFieldsToGame_MapsFieldsCorrectly()
    {
        var fields = new GameCreateFields("Doom Eternal","", "Rip and tear");

        var result = _mapper.Map<Game>(fields);

        Assert.Equal("Doom Eternal", result.Name);
        Assert.Equal("Rip and tear", result.Description);
    }
}