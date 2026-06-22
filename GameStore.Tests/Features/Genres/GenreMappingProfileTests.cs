using AutoMapper;
using GameStore.Application.Features.Genres;
using GameStore.Application.Features.Genres.Commands.CreateGenre;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
namespace GameStore.UnitTests.Features.Genres;

public class GenreMappingProfileTests
{
    private readonly IMapper _mapper;

    public GenreMappingProfileTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<GenreMappingProfile>();
        }, NullLoggerFactory.Instance);
        _mapper = configuration.CreateMapper();
    }

    [Fact]
    public void Map_GenreToGenreResponse_MapsAllFieldsCorrectly()
    {
        var genreId = Guid.NewGuid();
        var parentId = Guid.NewGuid();
        var genre = new Genre { Id = genreId, Name = "RPG", ParentGenreId = parentId };
        var expectedResponse = new GenreResponse(genreId, "RPG", parentId);

        var result = _mapper.Map<GenreResponse>(genre);

        Assert.Equal(expectedResponse, result);
    }

    [Fact]
    public void Map_GenreCreateFieldsToGenre_MapsFieldsCorrectly()
    {
        var parentId = Guid.NewGuid();
        var fields = new GenreCreateFields("Shooter", parentId);

        var result = _mapper.Map<Genre>(fields);

        Assert.Equal("Shooter", result.Name);
        Assert.Equal(parentId, result.ParentGenreId);
    }
}