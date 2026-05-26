using AutoMapper;
using GameStore.Application.DTOs.Platforms;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.MappingProfiles;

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
