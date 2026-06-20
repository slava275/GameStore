using AutoMapper;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Application.Features.Genres.Queries.GetById;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;

namespace GameStore.Tests.Features.Genres.Queries;

public class GetGenreByIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetGenreByIdQueryHandler _handler;

    public GetGenreByIdQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetGenreByIdQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenGenreExists_ReturnsMappedResponse()
    {
        var genreId = Guid.NewGuid();
        var query = new GetGenreByIdQuery(genreId);
        var genre = new Genre { Id = genreId, Name = "Action" };
        var expectedResponse = new GenreResponse(genreId, "Action", null);

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(genreId))
            .ReturnsAsync(genre);

        _mapperMock.Setup(m => m.Map<GenreResponse>(genre))
            .Returns(expectedResponse);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(expectedResponse, result);
    }

    [Fact]
    public async Task Handle_WhenGenreDoesNotExist_ThrowsEntityNotFoundException()
    {
        var genreId = Guid.NewGuid();
        var query = new GetGenreByIdQuery(genreId);

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByIdAsync(genreId))
            .ReturnsAsync((Genre?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
    }
}
