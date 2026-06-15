using AutoMapper;
using GameStore.Application.Features.Platforms.Commands;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Handlers;

public class CreatePlatformCommandHandler : IRequestHandler<CreatePlatformCommand, Guid>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public CreatePlatformCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Guid> Handle(CreatePlatformCommand request, CancellationToken cancellationToken)
    {
        var existingPlatform = await unitOfWork.PlatformRepository.GetByTypeAsync(request.Platform.Type);
        if (existingPlatform != null)
        {
            throw new RecordAlreadyExistsException("Platform with the same type already exists.");
        }

        var platform = mapper.Map<Platform>(request.Platform);

        await unitOfWork.PlatformRepository.AddAsync(platform);
        await unitOfWork.SaveChangesAsync();

        return platform.Id;
    }
}
