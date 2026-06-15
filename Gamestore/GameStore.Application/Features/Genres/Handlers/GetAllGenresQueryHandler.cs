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

public class GetAllGenresQueryHandler : IRequestHandler<GetAllGenresQuery, IEnumerable<GenreResponseDTO>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetAllGenresQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<GenreResponseDTO>> Handle(GetAllGenresQuery request, CancellationToken cancellationToken)
    {
        var genres = await unitOfWork.GenreRepository.GetAllAsync();
        return mapper.Map<IEnumerable<GenreResponseDTO>>(genres);
    }
}
