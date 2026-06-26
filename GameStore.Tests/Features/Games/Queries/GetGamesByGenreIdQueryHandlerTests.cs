using AutoMapper;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Features.Games.Queries.GetByGenreId;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;

namespace GameStore.Tests.Features.Games.Queries;

public class GetGamesByGenreIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetGamesByGenreIdQueryHandler _handler;

    public GetGamesByGenreIdQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetGamesByGenreIdQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCalled_ReturnsMappedGamesForGenre()
    {
        var genreId = Guid.NewGuid();
        var query = new GetGamesByGenreIdQuery(genreId);
        var games = new List<Game> { new Game { Id = Guid.NewGuid(), Name = "Action Game", Key = "action" } };
        var expectedResponses = new List<GameResponse> { new GameResponse(games[0].Id, "Action Game", "action", "Desc") };

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByGenreIdAsync(genreId))
            .ReturnsAsync(games);

        _mapperMock.Setup(m => m.Map<IEnumerable<GameResponse>>(games))
            .Returns(expectedResponses);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(expectedResponses.Count, result.Count());
    }
}
