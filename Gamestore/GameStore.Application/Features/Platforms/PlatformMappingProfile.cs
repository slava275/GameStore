using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Platforms.Commands.CreatePlatform;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms;

public class PlatformMappingProfile : Profile
{
    public PlatformMappingProfile()
    {
        CreateMap<Platform, PlatformResponseDTO>();

        CreateMap<PlatformCreateFields, Platform>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
    }
}