using AutoMapper;
using GameStore.WebAPI.DTOs.Platforms;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.MappingProfiles;

public class PlatformProfile : Profile
{
    public PlatformProfile()
    {
        //From Entity to DTO
        CreateMap<Platform, PlatformResponseDto>();

        //From DTO to Entity
        CreateMap<PlatformCreateFieldsDto, Platform>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<PlatformUpdateFieldsDto, Platform>();
    }
}
