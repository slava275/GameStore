using AutoMapper;
using GameStore.Application.DTOs.Genres;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.MappingProfiles;

public class GenreProfile : Profile
{
    public GenreProfile()
    {
        //From Entity to DTO
        CreateMap<Genre, GenreResponseDto>();

        //From DTO to Entity
        CreateMap<GenreCreateFieldsDto, Genre>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<GenreUpdateFieldsDto, Genre>();
    }
}
