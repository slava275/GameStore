using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Genres.Commands;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Mappings;

public class GenreProfile : Profile
{
    public GenreProfile()
    {
        CreateMap<Genre, GenreResponseDTO>();

        //From DTO to Entity
        CreateMap<GenreCreateFields, Genre>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
    }
}
