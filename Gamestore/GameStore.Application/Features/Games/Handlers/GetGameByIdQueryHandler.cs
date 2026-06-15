using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Handlers;

public class GetGameByIdQueryHandler : IRequestHandler<GetGameByIdQuery, GameResponseDTO>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetGameByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<GameResponseDTO> Handle(GetGameByIdQuery request, CancellationToken cancellationToken)
    {
        var game = await unitOfWork.GameRepository.GetByIdAsync(request.GameId);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with ID '{request.GameId}' not found.");
        }

        return mapper.Map<GameResponseDTO>(game);
    }
}
