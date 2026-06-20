using AutoMapper;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Features.Games.Queries.GetByPlatformId;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;

namespace GameStore.Tests.Features.Games.Queries;

public class GetGamesByPlatformIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetGamesByPlatformIdQueryHandler _handler;

    public GetGamesByPlatformIdQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetGamesByPlatformIdQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCalled_ReturnsMappedGamesForPlatform()
    {
        var platformId = Guid.NewGuid();
        var query = new GetGamesByPlatformIdQuery(platformId);
        var games = new List<Game> { new Game { Id = Guid.NewGuid(), Name = "PC Game", Key = "pc" } };
        var expectedResponses = new List<GameResponse> { new GameResponse(games[0].Id, "PC Game", "pc", "Desc") };

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByPlatformIdAsync(platformId))
            .ReturnsAsync(games);

        _mapperMock.Setup(m => m.Map<IEnumerable<GameResponse>>(games))
            .Returns(expectedResponses);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(expectedResponses.Count, result.Count());
    }
}
