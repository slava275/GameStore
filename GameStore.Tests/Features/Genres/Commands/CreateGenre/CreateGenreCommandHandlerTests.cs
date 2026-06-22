using AutoMapper;
using GameStore.Application.Features.Genres.Commands.CreateGenre;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Genres.Commands.CreateGenre;

public class CreateGenreCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CreateGenreCommandHandler _handler;

    public CreateGenreCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new CreateGenreCommandHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WithUniqueName_ReturnsGeneratedId()
    {
        var command = new CreateGenreCommand(new GenreCreateFields("Action", null));
        var expectedId = Guid.NewGuid();
        var genre = new Genre { Id = expectedId, Name = "Action" };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByNameAsync(command.Genre.Name))
            .ReturnsAsync((Genre?)null);

        _mapperMock.Setup(m => m.Map<Genre>(command.Genre))
            .Returns(genre);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(expectedId, result);
    }

    [Fact]
    public async Task Handle_WithUniqueName_CallsAddAndSave()
    {
        var command = new CreateGenreCommand(new GenreCreateFields("Action", null));
        var genre = new Genre { Id = Guid.NewGuid(), Name = "Action" };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByNameAsync(command.Genre.Name))
            .ReturnsAsync((Genre?)null);

        _mapperMock.Setup(m => m.Map<Genre>(command.Genre))
            .Returns(genre);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.GenreRepository.AddAsync(genre), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingName_ThrowsRecordAlreadyExistsException()
    {
        var command = new CreateGenreCommand(new GenreCreateFields("Action", null));
        var existingGenre = new Genre { Id = Guid.NewGuid(), Name = "Action" };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByNameAsync(command.Genre.Name))
            .ReturnsAsync(existingGenre);

        await Assert.ThrowsAsync<RecordAlreadyExistsException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithExistingName_NeverCallsAddOrSave()
    {
        var command = new CreateGenreCommand(new GenreCreateFields("Action", null));
        var existingGenre = new Genre { Id = Guid.NewGuid(), Name = "Action" };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByNameAsync(command.Genre.Name))
            .ReturnsAsync(existingGenre);

        await Assert.ThrowsAsync<RecordAlreadyExistsException>(async () =>
            await _handler.Handle(command, CancellationToken.None));

        _unitOfWorkMock.Verify(u => u.GenreRepository.AddAsync(It.IsAny<Genre>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
