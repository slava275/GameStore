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

public class UpdatePlatformCommandHandler : IRequestHandler<UpdatePlatformCommand>
{
    private readonly IUnitOfWork unitOfWork;

    public UpdatePlatformCommandHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdatePlatformCommand request, CancellationToken cancellationToken)
    {
        var existingPlatform = await unitOfWork.PlatformRepository.GetByIdAsync(request.Platform.Id);
        if (existingPlatform == null)
        {
            throw new EntityNotFoundException($"Platform with id {request.Platform.Id} not found.");
        }

        var existingRecord = await unitOfWork.PlatformRepository.GetByTypeAsync(request.Platform.Type);
        if (existingRecord != null && existingRecord.Id != request.Platform.Id)
        {
            throw new RecordAlreadyExistsException("Platform with the same type already exists.");
        }

        existingPlatform.Type = request.Platform.Type;

        unitOfWork.PlatformRepository.Update(existingPlatform);
        await unitOfWork.SaveChangesAsync();
    }
}
