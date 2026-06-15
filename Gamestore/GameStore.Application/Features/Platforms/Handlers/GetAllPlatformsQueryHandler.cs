using AutoMapper;
using GameStore.Application.DTOs;
using GameStore.Application.Features.Platforms.Queries;
using GameStore.Application.Interfaces.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Handlers;

public class GetAllPlatformsQueryHandler : IRequestHandler<GetAllPlatformsQuery, IEnumerable<PlatformResponseDTO>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetAllPlatformsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<PlatformResponseDTO>> Handle(GetAllPlatformsQuery request, CancellationToken cancellationToken)
    {
        var platforms = await unitOfWork.PlatformRepository.GetAllAsync();

        return mapper.Map<IEnumerable<PlatformResponseDTO>>(platforms);
    }
}
