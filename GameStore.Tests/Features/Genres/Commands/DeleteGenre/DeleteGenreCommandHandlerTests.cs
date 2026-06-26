using GameStore.Application.Features.Genres.Commands.DeleteGenre;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Genres.Commands.DeleteGenre;

public class DeleteGenreCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly DeleteGenreCommandHandler _handler;

    public DeleteGenreCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new DeleteGenreCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WhenGenreExistsAndNotInUse_CallsDeleteAndSave()
    {
        var genreId = Guid.NewGuid();
        var command = new DeleteGenreCommand(genreId);
        var genre = new Genre { Id = genreId, Name = "Test Genre" };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(genreId))
            .ReturnsAsync(genre);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByGenreIdAsync(genreId))
            .ReturnsAsync(new List<Game>());

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByParentGenreIdAsync(genreId))
            .ReturnsAsync(new List<Genre>());

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.GenreRepository.Delete(genre), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenGenreDoesNotExist_ThrowsEntityNotFoundException()
    {
        var genreId = Guid.NewGuid();
        var command = new DeleteGenreCommand(genreId);

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(genreId))
            .ReturnsAsync((Genre?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenGenreHasBoundGames_ThrowsEntityInUseException()
    {
        var genreId = Guid.NewGuid();
        var command = new DeleteGenreCommand(genreId);
        var genre = new Genre { Id = genreId, Name = "Test Genre" };
        var boundGames = new List<Game> { new Game { Id = Guid.NewGuid(), Name = "Doom", Key = "doom" } };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(genreId))
            .ReturnsAsync(genre);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByGenreIdAsync(genreId))
            .ReturnsAsync(boundGames);

        var exception = await Assert.ThrowsAsync<EntityInUseException>(async () =>
            await _handler.Handle(command, CancellationToken.None));

        Assert.Contains("associated with existing games", exception.Message);
    }

    [Fact]
    public async Task Handle_WhenGenreHasChildGenres_ThrowsEntityInUseException()
    {
        var genreId = Guid.NewGuid();
        var command = new DeleteGenreCommand(genreId);
        var genre = new Genre { Id = genreId, Name = "Test Genre" };
        var childGenres = new List<Genre> { new Genre { Id = Guid.NewGuid(), ParentGenreId = genreId, Name = "Child Genre" } };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(genreId))
            .ReturnsAsync(genre);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByGenreIdAsync(genreId))
            .ReturnsAsync(new List<Game>());

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByParentGenreIdAsync(genreId))
            .ReturnsAsync(childGenres);

        var exception = await Assert.ThrowsAsync<EntityInUseException>(async () =>
            await _handler.Handle(command, CancellationToken.None));

        Assert.Contains("has child genres", exception.Message);
    }
}
