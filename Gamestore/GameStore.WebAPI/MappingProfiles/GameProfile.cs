using AutoMapper;
using GameStore.WebAPI.DTOs.Games;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.WebAPI.MappingProfiles;

public class GameProfile : Profile
{
    public GameProfile()
    {
        // From Entity to DTO
        CreateMap<Game, GameResponseDto>();

        // From DTO to Entity
        CreateMap<GameCreateFieldsDto, Game>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<GameUpdateFieldsDto, Game>();
    }
}
