using AutoMapper;
using GameStore.Application.Features.Platforms.Commands.UpdatePlatform;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Platforms.Commands;

public class UpdatePlatformCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UpdatePlatformCommandHandler _handler;

    public UpdatePlatformCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new UpdatePlatformCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingPlatformAndUniqueType_CallsUpdateAndSave()
    {
        var command = new UpdatePlatformCommand(new PlatformUpdateFields(Guid.NewGuid(), "PlayStation 5"));
        var existingPlatform = new Platform { Id = command.Platform.Id, Type = "PlayStation 4" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(command.Platform.Id))
            .ReturnsAsync(existingPlatform);

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByTypeAsync(command.Platform.Type))
            .ReturnsAsync((Platform?)null);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.PlatformRepository.Update(existingPlatform), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingPlatformAndUniqueType_UpdatesPropertiesCorrectly()
    {
        var command = new UpdatePlatformCommand(new PlatformUpdateFields(Guid.NewGuid(), "PlayStation 5"));
        var existingPlatform = new Platform { Id = command.Platform.Id, Type = "PlayStation 4" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(command.Platform.Id))
            .ReturnsAsync(existingPlatform);

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByTypeAsync(command.Platform.Type))
            .ReturnsAsync((Platform?)null);

        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("PlayStation 5", existingPlatform.Type);
    }

    [Fact]
    public async Task Handle_WhenPlatformDoesNotExist_ThrowsEntityNotFoundException()
    {
        var command = new UpdatePlatformCommand(new PlatformUpdateFields(Guid.NewGuid(), "Nintendo"));

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(command.Platform.Id))
            .ReturnsAsync((Platform?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenTypeDuplicatedByAnotherPlatform_ThrowsRecordAlreadyExistsException()
    {
        var targetId = Guid.NewGuid();
        var conflictId = Guid.NewGuid();
        var command = new UpdatePlatformCommand(new PlatformUpdateFields(targetId, "PC"));
        var existingPlatform = new Platform { Id = targetId, Type = "Old Type" };
        var duplicatePlatform = new Platform { Id = conflictId, Type = "PC" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(targetId))
            .ReturnsAsync(existingPlatform);

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByTypeAsync("PC"))
            .ReturnsAsync(duplicatePlatform);

        await Assert.ThrowsAsync<RecordAlreadyExistsException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }
}
