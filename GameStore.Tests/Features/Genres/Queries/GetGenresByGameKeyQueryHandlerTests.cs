using AutoMapper;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Application.Features.Genres.Queries.GetByGameKey;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;

namespace GameStore.Tests.Features.Genres.Queries;

public class GetGenresByGameKeyQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetGenresByGameKeyQueryHandler _handler;

    public GetGenresByGameKeyQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetGenresByGameKeyQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_WithInvalidKey_ThrowsArgumentException(string key)
    {
        var query = new GetGenresByGameKeyQuery(key);

        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithValidKey_ReturnsMappedGenreResponses()
    {
        var gameKey = "doom";
        var query = new GetGenresByGameKeyQuery(gameKey);
        var genres = new List<Genre> { new Genre { Id = Guid.NewGuid(), Name = "Action" } };
        var expectedResponses = new List<GenreResponse> { new GenreResponse(genres[0].Id, "Action", null) };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByGameKeyAsync(gameKey))
            .ReturnsAsync(genres);

        _mapperMock.Setup(m => m.Map<IEnumerable<GenreResponse>>(genres))
            .Returns(expectedResponses);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(expectedResponses, result);
    }
}
