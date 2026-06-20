using GameStore.Application.Features.Games.Queries.DownloadFile;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;
using System.Text;

namespace GameStore.Tests.Features.Games.Queries;

public class DownloadGameFileQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly DownloadGameFileQueryHandler _handler;

    public DownloadGameFileQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new DownloadGameFileQueryHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_GameNotFound_ThrowsEntityNotFoundException()
    {
        var query = new DownloadGameFileQuery("missing");

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByKeyAsync("missing"))
            .ReturnsAsync((Game?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_GameExists_ReturnsValidFileBytesAndName()
    {
        var query = new DownloadGameFileQuery("doom");
        var game = new Game { Id = Guid.NewGuid(), Name = "Doom", Key = "doom" };

        _unitOfWorkMock.Setup(u => u.GameRepository.GetByKeyAsync("doom"))
            .ReturnsAsync(game);

        var (fileContents, fileName) = await _handler.Handle(query, CancellationToken.None);

        Assert.NotEmpty(fileContents);
        Assert.Equal("_Doom.txt", fileName);
        var contentString = Encoding.UTF8.GetString(fileContents);
        Assert.Contains("Doom", contentString);
    }
}
