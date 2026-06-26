using AutoMapper;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Features.Games.Queries.GetById;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Games.Queries;

public class GetGameByIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetGameByIdQueryHandler _handler;

    public GetGameByIdQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetGameByIdQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_GameNotFound_ThrowsEntityNotFoundException()
    {
        var gameId = Guid.NewGuid();
        var query = new GetGameByIdQuery(gameId);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByIdAsync(gameId))
            .ReturnsAsync((Game?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_GameExists_ReturnsMappedGameResponse()
    {
        var gameId = Guid.NewGuid();
        var query = new GetGameByIdQuery(gameId);
        var game = new Game { Id = gameId, Name = "Minecraft", Key = "minecraft" };
        var expectedResponse = new GameResponse(gameId, "Minecraft", "minecraft", "Desc");

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByIdAsync(gameId))
            .ReturnsAsync(game);

        _mapperMock.Setup(m => m.Map<GameResponse>(game))
            .Returns(expectedResponse);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(expectedResponse, result);
    }
}
