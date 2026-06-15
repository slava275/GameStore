using AutoMapper;
using GameStore.Application.Features.Games.Commands;
using GameStore.Application.DTOs;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Mappings;

public class GameProfile : Profile
{
    public GameProfile()
    {
        CreateMap<Game, GameResponseDTO>();

        CreateMap<GameCreateFields, Game>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
    }
}
