using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Application.Interfaces.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Handlers;

public class GetGenresByGameKeyQueryHandler : IRequestHandler<GetGenresByGameKeyQuery, IEnumerable<GenreResponseDTO>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetGenresByGameKeyQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<GenreResponseDTO>> Handle(GetGenresByGameKeyQuery request, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.GameKey);

        var genres = await unitOfWork.GenreRepository.GetByGameKeyAsync(request.GameKey);
        return mapper.Map<IEnumerable<GenreResponseDTO>>(genres);
    }
}
