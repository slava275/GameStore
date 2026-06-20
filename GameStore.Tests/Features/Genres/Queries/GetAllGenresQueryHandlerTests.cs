using AutoMapper;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Application.Features.Genres.Queries.GetAll;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;

namespace GameStore.Tests.Features.Genres.Queries;

public class GetAllGenresQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetAllGenresQueryHandler _handler;

    public GetAllGenresQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetAllGenresQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCalled_ReturnsAllMappedGenreResponses()
    {
        var query = new GetAllGenresQuery();
        var genres = new List<Genre>
        {
            new Genre { Id = Guid.NewGuid(), Name = "Action" },
            new Genre { Id = Guid.NewGuid(), Name = "Shooter", ParentGenreId = Guid.NewGuid() }
        };
        var expectedResponses = new List<GenreResponse>
        {
            new GenreResponse(genres[0].Id, "Action", null),
            new GenreResponse(genres[1].Id, "Shooter", genres[1].ParentGenreId)
        };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetAllAsync())
            .ReturnsAsync(genres);

        _mapperMock.Setup(m => m.Map<IEnumerable<GenreResponse>>(genres))
            .Returns(expectedResponses);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(expectedResponses, result);
    }
}
