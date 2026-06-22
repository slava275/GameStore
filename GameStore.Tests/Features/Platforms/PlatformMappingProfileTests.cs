using AutoMapper;
using GameStore.Application.Features.Platforms;
using GameStore.Application.Features.Platforms.Commands.CreatePlatform;
using GameStore.Application.Features.Platforms.Queries;
using GameStore.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using Xunit;

namespace GameStore.UnitTests.Features.Platforms;

public class PlatformMappingProfileTests
{
    private readonly IMapper _mapper;

    public PlatformMappingProfileTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PlatformMappingProfile>();
        }, NullLoggerFactory.Instance);
        _mapper = configuration.CreateMapper();
    }

    [Fact]
    public void Map_PlatformToPlatformResponse_MapsAllFieldsCorrectly()
    {
        var platformId = Guid.NewGuid();
        var platform = new Platform { Id = platformId, Type = "Nintendo Switch" };
        var expectedResponse = new PlatformResponse(platformId, "Nintendo Switch");

        var result = _mapper.Map<PlatformResponse>(platform);

        Assert.Equal(expectedResponse, result);
    }

    [Fact]
    public void Map_PlatformCreateFieldsToPlatform_GeneratesNewIdAndMapsType()
    {
        var fields = new PlatformCreateFields("PlayStation 5");

        var result = _mapper.Map<Platform>(fields);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("PlayStation 5", result.Type);
    }
}