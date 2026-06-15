using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Genres.Queries;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Handlers;

public class GetGenreByIdQueryHandler : IRequestHandler<GetGenreByIdQuery, GenreResponseDTO>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetGenreByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<GenreResponseDTO> Handle(GetGenreByIdQuery request, CancellationToken cancellationToken)
    {
        var genre = await unitOfWork.GenreRepository.GetByIdAsync(request.Id);

        if (genre == null)
        {
            throw new EntityNotFoundException($"Genre with id {request.Id} not found.");
        }

        return mapper.Map<GenreResponseDTO>(genre);
    }
}
