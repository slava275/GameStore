using AutoMapper;
using GameStore.Application.Features.Platforms.Queries;
using GameStore.Application.Features.Platforms.Queries.GetByGameKey;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Tests.Features.Platforms.Queries;

public class GetPlatformsByGameKeyQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetPlatformsByGameKeyQueryHandler _handler;

    public GetPlatformsByGameKeyQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetPlatformsByGameKeyQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_WithInvalidKey_ThrowsArgumentException(string key)
    {
        var query = new GetPlatformsByGameKeyQuery(key);

        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithValidKey_ReturnsMappedPlatformResponses()
    {
        var gameKey = "doom";
        var query = new GetPlatformsByGameKeyQuery(gameKey);
        var platforms = new List<Platform> { new Platform { Id = Guid.NewGuid(), Type = "PC" } };
        var expectedResponses = new List<PlatformResponse> { new PlatformResponse(platforms[0].Id, "PC") };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByGameKeyAsync(gameKey))
            .ReturnsAsync(platforms);

        _mapperMock.Setup(m => m.Map<IEnumerable<PlatformResponse>>(platforms))
            .Returns(expectedResponses);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(expectedResponses, result);
    }
}
