using AutoMapper;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Application.Features.Genres.Queries.GetByParentId;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;

namespace GameStore.Tests.Features.Genres.Queries;

public class GetGenresByParentIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetGenresByParentIdQueryHandler _handler;

    public GetGenresByParentIdQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetGenresByParentIdQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCalled_ReturnsMappedSubgenres()
    {
        var parentId = Guid.NewGuid();
        var query = new GetGenresByParentIdQuery(parentId);
        var subgenres = new List<Genre> { new Genre { Id = Guid.NewGuid(), Name = "Shooter", ParentGenreId = parentId } };
        var expectedResponses = new List<GenreResponse> { new GenreResponse(subgenres[0].Id, "Shooter", parentId) };

        _unitOfWorkMock.Setup(u => u.GenreRepository.GetByParentGenreIdAsync(parentId))
            .ReturnsAsync(subgenres);

        _mapperMock.Setup(m => m.Map<IEnumerable<GenreResponse>>(subgenres))
            .Returns(expectedResponses);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(expectedResponses, result);
    }
}
