using AutoMapper;
using GameStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameStore.Application.Features.Games.Commands.CreateGame;
using GameStore.Application.Features.Games.Queries;

namespace GameStore.Application.Features.Games;

public class GameMappingProfile : Profile
{
    public GameMappingProfile()
    {
        CreateMap<Game, GameResponse>();

        CreateMap<GameCreateFields, Game>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));
    }
}
