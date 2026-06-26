using AutoMapper;
using GameStore.Application.Interfaces.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Queries.GetAll;

public class GetAllPlatformsQueryHandler : IRequestHandler<GetAllPlatformsQuery, IEnumerable<PlatformResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GetAllPlatformsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<PlatformResponse>> Handle(GetAllPlatformsQuery request, CancellationToken cancellationToken)
    {
        var platforms = await unitOfWork.PlatformRepository.GetAllAsync();

        return mapper.Map<IEnumerable<PlatformResponse>>(platforms);
    }
}
