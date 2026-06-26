using AutoMapper;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Features.Games.Queries.GetAllGames;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;

namespace GameStore.Tests.Features.Games.Queries;

public class GetAllGamesQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetAllGamesQueryHandler _handler;

    public GetAllGamesQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetAllGamesQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCalled_ReturnsAllMappedGameResponses()
    {
        var query = new GetAllGamesQuery();
        var games = new List<Game>
        {
            new Game { Id = Guid.NewGuid(), Name = "Game 1", Key = "g1" },
            new Game { Id = Guid.NewGuid(), Name = "Game 2", Key = "g2" }
        };
        var expectedResponses = new List<GameResponse>
        {
            new GameResponse(games[0].Id, "Game 1", "g1", "Desc"),
            new GameResponse(games[1].Id, "Game 2", "g2", "Desc")
        };

        _unitOfWorkMock.Setup(u => u.GameRepository.GetAllAsync())
            .ReturnsAsync(games);

        _mapperMock.Setup(m => m.Map<IEnumerable<GameResponse>>(games))
            .Returns(expectedResponses);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(expectedResponses.Count, result.Count());
    }
}
