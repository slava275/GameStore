using GameStore.Application.Features.Platforms.Commands.DeletePlatform;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Platforms.Commands.DeletePlatform;

public class DeletePlatformCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly DeletePlatformCommandHandler _handler;

    public DeletePlatformCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new DeletePlatformCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WhenPlatformExistsAndNotInUse_CallsDeleteAndSave()
    {
        var platformId = Guid.NewGuid();
        var command = new DeletePlatformCommand(platformId);
        var platform = new Platform { Id = platformId, Type = "Test Platform" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(platformId))
            .ReturnsAsync(platform);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByPlatformIdAsync(platformId))
            .ReturnsAsync(new List<Game>());

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.PlatformRepository.Delete(platform), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPlatformDoesNotExist_ThrowsEntityNotFoundException()
    {
        var platformId = Guid.NewGuid();
        var command = new DeletePlatformCommand(platformId);

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(platformId))
            .ReturnsAsync((Platform?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenPlatformHasBoundGames_ThrowsEntityInUseException()
    {
        var platformId = Guid.NewGuid();
        var command = new DeletePlatformCommand(platformId);
        var platform = new Platform { Id = platformId, Type = "Test Platform" };
        var boundGames = new List<Game> { new Game { Id = Guid.NewGuid(), Name = "Witcher", Key = "witcher" } };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(platformId))
            .ReturnsAsync(platform);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByPlatformIdAsync(platformId))
            .ReturnsAsync(boundGames);

        await Assert.ThrowsAsync<EntityInUseException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }
}