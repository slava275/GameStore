using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Interfaces.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Queries.GetByParentId;

public class GetGenresByParentIdQueryHandler : IRequestHandler<GetGenresByParentIdQuery, IEnumerable<GenreResponseDTO>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetGenresByParentIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<GenreResponseDTO>> Handle(GetGenresByParentIdQuery request, CancellationToken cancellationToken)
    {
        var genres = await unitOfWork.GenreRepository.GetByParentGenreIdAsync(request.ParentId);
        return mapper.Map<IEnumerable<GenreResponseDTO>>(genres);
    }
}
