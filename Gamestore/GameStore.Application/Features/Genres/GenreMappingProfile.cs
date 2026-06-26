using AutoMapper;
using GameStore.Application.Features.Genres.Commands.CreateGenre;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres;

public class GenreMappingProfile : Profile
{
    public GenreMappingProfile()
    {
        CreateMap<Genre, GenreResponse>();

        CreateMap<GenreCreateFields, Genre>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
    }
}
