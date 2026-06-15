using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Handlers;

public class GetGamesByGenreIdQueryHandler : IRequestHandler<GetGamesByGenreIdQuery, IEnumerable<GameResponseDTO>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetGamesByGenreIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<GameResponseDTO>> Handle(GetGamesByGenreIdQuery request, CancellationToken cancellationToken)
    {
        var games = await unitOfWork.GameRepository.GetByGenreIdAsync(request.GenreId);
        return mapper.Map<IEnumerable<GameResponseDTO>>(games);
    }
}
