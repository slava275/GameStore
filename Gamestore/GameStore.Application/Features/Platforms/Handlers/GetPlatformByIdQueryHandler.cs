using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Platforms.Queries;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Handlers;

public class GetPlatformByIdQueryHandler : IRequestHandler<GetPlatformByIdQuery, PlatformResponseDTO>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetPlatformByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<PlatformResponseDTO> Handle(GetPlatformByIdQuery request, CancellationToken cancellationToken)
    {
        var platform = await unitOfWork.PlatformRepository.GetByIdAsync(request.Id);

        if (platform == null)
        {
            throw new EntityNotFoundException($"Platform with id {request.Id} not found.");
        }

        return mapper.Map<PlatformResponseDTO>(platform);
    }
}
