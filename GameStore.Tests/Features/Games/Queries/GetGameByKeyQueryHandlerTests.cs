using AutoMapper;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Features.Games.Queries.GetByKey;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Games.Queries;

public class GetGameByKeyQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetGameByKeyQueryHandler _handler;

    public GetGameByKeyQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetGameByKeyQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_GameNotFound_ThrowsEntityNotFoundException()
    {
        var query = new GetGameByKeyQuery("missing");
        _unitOfWorkMock.Setup(u => u.GameRepository.GetByKeyAsync("missing"))
            .ReturnsAsync((Game?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_GameExists_ReturnsMappedGameResponse()
    {
        var query = new GetGameByKeyQuery("minecraft");
        var game = new Game { Id = Guid.NewGuid(), Name = "Minecraft", Key = "minecraft" };
        var expectedResponse = new GameResponse(game.Id, "Minecraft", "minecraft", "Desc");

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByKeyAsync("minecraft"))
            .ReturnsAsync(game);

        _mapperMock.Setup(m => m.Map<GameResponse>(game)).Returns(expectedResponse);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(expectedResponse, result);
    }
}
