using AutoMapper;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Queries.GetByGenreId;

public class GetGamesByGenreIdQueryHandler : IRequestHandler<GetGamesByGenreIdQuery, IEnumerable<GameResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetGamesByGenreIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<GameResponse>> Handle(GetGamesByGenreIdQuery request, CancellationToken cancellationToken)
    {
        var games = await unitOfWork.GameRepository.GetByGenreIdAsync(request.GenreId);
        return mapper.Map<IEnumerable<GameResponse>>(games);
    }
}
