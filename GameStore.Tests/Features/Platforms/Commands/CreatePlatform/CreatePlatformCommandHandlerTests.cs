using AutoMapper;
using GameStore.Application.Features.Platforms.Commands.CreatePlatform;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Platforms.Commands.CreatePlatform;

public class CreatePlatformCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CreatePlatformCommandHandler _handler;

    public CreatePlatformCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new CreatePlatformCommandHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WithUniqueType_ReturnsGeneratedId()
    {
        var command = new CreatePlatformCommand(new PlatformCreateFields("Xbox"));
        var expectedId = Guid.NewGuid();
        var platform = new Platform { Id = expectedId, Type = "Xbox" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByTypeAsync(command.Platform.Type))
            .ReturnsAsync((Platform?)null);

        _mapperMock.Setup(m => m.Map<Platform>(command.Platform))
            .Returns(platform);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(expectedId, result);
    }

    [Fact]
    public async Task Handle_WithUniqueType_CallsAddAndSave()
    {
        var command = new CreatePlatformCommand(new PlatformCreateFields("Xbox"));
        var platform = new Platform { Id = Guid.NewGuid(), Type = "Xbox" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByTypeAsync(command.Platform.Type))
            .ReturnsAsync((Platform?)null);

        _mapperMock.Setup(m => m.Map<Platform>(command.Platform))
            .Returns(platform);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.PlatformRepository.AddAsync(platform), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingType_ThrowsRecordAlreadyExistsException()
    {
        var command = new CreatePlatformCommand(new PlatformCreateFields("PC"));
        var existingPlatform = new Platform { Id = Guid.NewGuid(), Type = "PC" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByTypeAsync(command.Platform.Type))
            .ReturnsAsync(existingPlatform);

        await Assert.ThrowsAsync<RecordAlreadyExistsException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithExistingType_NeverCallsAddOrSave()
    {
        var command = new CreatePlatformCommand(new PlatformCreateFields("PC"));
        var existingPlatform = new Platform { Id = Guid.NewGuid(), Type = "PC" };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByTypeAsync(command.Platform.Type))
            .ReturnsAsync(existingPlatform);

        await Assert.ThrowsAsync<RecordAlreadyExistsException>(async () =>
            await _handler.Handle(command, CancellationToken.None));

        _unitOfWorkMock.Verify(u => u.PlatformRepository.AddAsync(It.IsAny<Platform>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
