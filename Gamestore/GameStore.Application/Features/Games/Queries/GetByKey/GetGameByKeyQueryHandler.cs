using AutoMapper;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Queries.GetByKey;

public class GetGameByKeyQueryHandler : IRequestHandler<GetGameByKeyQuery, GameResponse>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetGameByKeyQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<GameResponse> Handle(GetGameByKeyQuery request, CancellationToken cancellationToken)
    {
        var game = await unitOfWork.GameRepository.GetByKeyAsync(request.GameKey);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key '{request.GameKey}' not found.");
        }

        return mapper.Map<GameResponse>(game);
    }
}
