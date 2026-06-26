using GameStore.Application.Features.Games.Commands.UpdateGame;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Games.Commands.UpdateGame;

public class UpdateGameCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UpdateGameCommandHandler _handler;

    public UpdateGameCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new UpdateGameCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_GameNotFound_ThrowsEntityNotFoundException()
    {
        var command = new UpdateGameCommand(new GameUpdateFields(Guid.NewGuid(), "Ghost", "Desc", "key"), null, null);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByIdWithRelationsAsync(command.Game.Id))
            .ReturnsAsync((Game?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ValidUpdate_UpdatesBaseFieldsAndCallsUpdateWithSave()
    {
        var gameId = Guid.NewGuid();
        var command = new UpdateGameCommand(new GameUpdateFields(gameId, "New Name", "new-key", "New Desc"), null, null);
        var existingGame = new Game { Id = gameId, Name = "Old Name", Description = "Old Desc", Key = "old-key" };

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByIdWithRelationsAsync(gameId))
            .ReturnsAsync(existingGame);

        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("New Name", existingGame.Name);
        Assert.Equal("New Desc", existingGame.Description);
        Assert.Equal("new-key", existingGame.Key);

        _unitOfWorkMock.Verify(u => u.GameRepository.Update(existingGame), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNewRelationships_ClearsAndRepopulatesNavigationCollections()
    {
        var gameId = Guid.NewGuid();
        var newGenreId = Guid.NewGuid();
        var newPlatformId = Guid.NewGuid();
        var command = new UpdateGameCommand(
            new GameUpdateFields(gameId, "Name", "Desc", "key"),
            new[] { newGenreId },
            new[] { newPlatformId });

        var existingGame = new Game { Id = gameId, Name = "Name", Key = "key" };
        existingGame.GameGenres.Add(new GameGenre { GameId = gameId, GenreId = Guid.NewGuid() });
        existingGame.GamePlatforms.Add(new GamePlatform { GameId = gameId, PlatformId = Guid.NewGuid() });

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByIdWithRelationsAsync(gameId))
            .ReturnsAsync(existingGame);

        await _handler.Handle(command, CancellationToken.None);

        Assert.Single(existingGame.GameGenres);
        Assert.Contains(existingGame.GameGenres, gg => gg.GenreId == newGenreId);
        Assert.Single(existingGame.GamePlatforms);
        Assert.Contains(existingGame.GamePlatforms, gp => gp.PlatformId == newPlatformId);
    }

    [Fact]
    public async Task Handle_WhenRelationshipsAreNull_IgnoresThemAndDoesNotClearCollections()
    {
        var gameId = Guid.NewGuid();
        var command = new UpdateGameCommand(new GameUpdateFields(gameId, "Name", "Desc", "key"), null, null);
        var existingGame = new Game { Id = gameId, Name = "Name", Key = "key" };
        existingGame.GamePlatforms.Add(new GamePlatform { GameId = gameId, PlatformId = Guid.NewGuid() });

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByIdWithRelationsAsync(gameId))
            .ReturnsAsync(existingGame);

        await _handler.Handle(command, CancellationToken.None);

        Assert.Single(existingGame.GamePlatforms);
    }
}
