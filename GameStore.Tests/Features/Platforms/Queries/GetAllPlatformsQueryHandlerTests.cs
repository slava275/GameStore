using AutoMapper;
using GameStore.Application.Features.Platforms.Queries;
using GameStore.Application.Features.Platforms.Queries.GetAll;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Tests.Features.Platforms.Queries;

public class GetAllPlatformsQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetAllPlatformsQueryHandler _handler;

    public GetAllPlatformsQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetAllPlatformsQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCalled_ReturnsAllMappedPlatforms()
    {
        var query = new GetAllPlatformsQuery();
        var platforms = new List<Platform>
        {
            new Platform { Id = Guid.NewGuid(), Type = "PC" },
            new Platform { Id = Guid.NewGuid(), Type = "PS5" }
        };
        var expectedResponse = new List<PlatformResponse>
        {
            new PlatformResponse(platforms[0].Id, "PC"),
            new PlatformResponse(platforms[1].Id, "PS5")
        };

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetAllAsync())
            .ReturnsAsync(platforms);

        _mapperMock.Setup(m => m.Map<IEnumerable<PlatformResponse>>(platforms))
            .Returns(expectedResponse);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(expectedResponse, result);
    }
}
