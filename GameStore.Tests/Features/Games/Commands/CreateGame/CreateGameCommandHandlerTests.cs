using AutoMapper;
using GameStore.Application.Features.Games.Commands.CreateGame;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;

namespace GameStore.Tests.Features.Games.Commands.CreateGame;

public class CreateGameCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CreateGameCommandHandler _handler;

    public CreateGameCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new CreateGameCommandHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenKeyIsEmptyAndPrefixUnique_GeneratesPureBaseKey()
    {
        var command = new CreateGameCommand(new GameCreateFields("Witcher 3", "", "Desc"), null, null);
        var gameEntity = new Game { Id = Guid.NewGuid(), Name = "Witcher 3", Key = "" };

        _mapperMock.Setup(m => m.Map<Game>(command.Game)).Returns(gameEntity);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetKeysByPrefixAsync("witcher-3"))
            .ReturnsAsync(new List<string>());

        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("witcher-3", gameEntity.Key);
    }

    [Fact]
    public async Task Handle_WhenKeyIsEmptyAndPrefixExists_AppendsIncrementedCounterToKey()
    {
        var command = new CreateGameCommand(new GameCreateFields("Witcher 3", "", "Desc"), null, null);
        var gameEntity = new Game { Id = Guid.NewGuid(), Name = "Witcher 3", Key = "" };
        var existingKeys = new List<string> { "witcher-3" };

        _mapperMock.Setup(m => m.Map<Game>(command.Game)).Returns(gameEntity);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetKeysByPrefixAsync("witcher-3"))
            .ReturnsAsync(existingKeys);

        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal("witcher-3-1", gameEntity.Key);
    }

    [Fact]
    public async Task Handle_WithGenresAndPlatforms_PopulatesNavigationCollections()
    {
        var genreId = Guid.NewGuid();
        var platformId = Guid.NewGuid();
        var command = new CreateGameCommand(
            new GameCreateFields("Cyberpunk", "cyberpunk", "Desc"),
            new[] { genreId },
            new[] { platformId });
        var gameEntity = new Game { Id = Guid.NewGuid(), Name = "Cyberpunk", Key = "cyberpunk" };

        _mapperMock.Setup(m => m.Map<Game>(command.Game)).Returns(gameEntity);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetKeysByPrefixAsync("cyberpunk"))
            .ReturnsAsync(new List<string>());

        await _handler.Handle(command, CancellationToken.None);

        Assert.Single(gameEntity.GameGenres);
        Assert.Contains(gameEntity.GameGenres, gg => gg.GenreId == genreId);
        Assert.Single(gameEntity.GamePlatforms);
        Assert.Contains(gameEntity.GamePlatforms, gp => gp.PlatformId == platformId);
    }

    [Fact]
    public async Task Handle_ValidRequest_CallsAddAndSaveWithGeneratedId()
    {
        var command = new CreateGameCommand(new GameCreateFields("Tetris", "tetris", "Desc"), null, null);
        var expectedId = Guid.NewGuid();
        var gameEntity = new Game { Id = expectedId, Name = "Tetris", Key = "tetris" };

        _mapperMock.Setup(m => m.Map<Game>(command.Game)).Returns(gameEntity);

        _unitOfWorkMock.Setup(u => u.GameRepository.GetKeysByPrefixAsync("tetris"))
            .ReturnsAsync(new List<string>());

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(expectedId, result);
        _unitOfWorkMock.Verify(u => u.GameRepository.AddAsync(gameEntity), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
