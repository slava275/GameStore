using GameStore.Application.Features.Games.Commands.DeleteGame;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Games.Commands.DeleteGame;

public class DeleteGameCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly DeleteGameCommandHandler _handler;

    public DeleteGameCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new DeleteGameCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_GameNotFound_ThrowsEntityNotFoundException()
    {
        var command = new DeleteGameCommand("non-existent");

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByKeyAsync("non-existent"))
            .ReturnsAsync((Game?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_GameExists_CallsDeleteAndSave()
    {
        var command = new DeleteGameCommand("tetris");
        var game = new Game { Id = Guid.NewGuid(), Key = "tetris", Name = "Tetris" };

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByKeyAsync("tetris"))
            .ReturnsAsync(game);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.GameRepository.Delete(game), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}