using AutoMapper;
using GameStore.Application.Interfaces.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Queries.GetByPlatformId;

public class GetGamesByPlatformIdQueryHandler : IRequestHandler<GetGamesByPlatformIdQuery, IEnumerable<GameResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    public GetGamesByPlatformIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }
    public async Task<IEnumerable<GameResponse>> Handle(GetGamesByPlatformIdQuery request, CancellationToken cancellationToken)
    {
        var games = await unitOfWork.GameRepository.GetByPlatformIdAsync(request.PlatformId);
        return mapper.Map<IEnumerable<GameResponse>>(games);
    }
}
