using AutoMapper;
using GameStore.Application.Features.Platforms.Queries;
using GameStore.Application.Features.Platforms.Queries.GetById;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Tests.Features.Platforms.Queries;

public class GetPlatformByIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetPlatformByIdQueryHandler _handler;

    public GetPlatformByIdQueryHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetPlatformByIdQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenPlatformExists_ReturnsMappedResponse()
    {
        var platformId = Guid.NewGuid();
        var query = new GetPlatformByIdQuery(platformId);
        var platform = new Platform { Id = platformId, Type = "PC" };
        var expectedResponse = new PlatformResponse(platformId, "PC");

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(platformId))
            .ReturnsAsync(platform);

        _mapperMock.Setup(m => m.Map<PlatformResponse>(platform))
            .Returns(expectedResponse);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(expectedResponse, result);
    }

    [Fact]
    public async Task Handle_WhenPlatformDoesNotExist_ThrowsEntityNotFoundException()
    {
        var platformId = Guid.NewGuid();
        var query = new GetPlatformByIdQuery(platformId);

        _unitOfWorkMock.Setup(u => u.PlatformRepository.GetByIdAsync(platformId))
            .ReturnsAsync((Platform?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
    }
}
