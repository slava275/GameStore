using AutoMapper;
using GameStore.Application.Features.Genres.Commands.UpdateGenre;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Genres.Commands.UpdateGenre;

public class UpdateGenreCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UpdateGenreCommandHandler _handler;

    public UpdateGenreCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new UpdateGenreCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingGenreAndUniqueName_CallsUpdateAndSave()
    {
        var genreId = Guid.NewGuid();
        var parentId = Guid.NewGuid();
        var command = new UpdateGenreCommand(new GenreUpdateFields(genreId, "Adventure", parentId));
        var existingGenre = new Genre { Id = genreId, Name = "Action", ParentGenreId = null };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(command.Genre.Id))
            .ReturnsAsync(existingGenre);

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByNameAsync(command.Genre.Name))
            .ReturnsAsync((Genre?)null);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.GenreRepository.Update(existingGenre), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingGenreAndUniqueName_UpdatesPropertiesCorrectly()
    {
        var genreId = Guid.NewGuid();
        var parentId = Guid.NewGuid();
        var command = new UpdateGenreCommand(new GenreUpdateFields(genreId, "Adventure", parentId));
        var existingGenre = new Genre { Id = genreId, Name = "Action", ParentGenreId = null };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(command.Genre.Id))
            .ReturnsAsync(existingGenre);

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByNameAsync(command.Genre.Name))
            .ReturnsAsync((Genre?)null);

        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("Adventure", existingGenre.Name);
        Assert.Equal(parentId, existingGenre.ParentGenreId);
    }

    [Fact]
    public async Task Handle_WhenGenreDoesNotExist_ThrowsEntityNotFoundException()
    {
        var command = new UpdateGenreCommand(new GenreUpdateFields(Guid.NewGuid(), "RPG", null));

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(command.Genre.Id))
            .ReturnsAsync((Genre?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenNameDuplicatedByAnotherGenre_ThrowsRecordAlreadyExistsException()
    {
        var targetId = Guid.NewGuid();
        var conflictId = Guid.NewGuid();
        var command = new UpdateGenreCommand(new GenreUpdateFields(targetId, "RPG", null));
        var existingGenre = new Genre { Id = targetId, Name = "Old Name" };
        var duplicateGenre = new Genre { Id = conflictId, Name = "RPG" };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(targetId))
            .ReturnsAsync(existingGenre);

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByNameAsync("RPG"))
            .ReturnsAsync(duplicateGenre);

        await Assert.ThrowsAsync<RecordAlreadyExistsException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }
}
