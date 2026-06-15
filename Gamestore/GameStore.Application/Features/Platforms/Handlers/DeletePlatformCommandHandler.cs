using GameStore.Application.Features.Platforms.Commands;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Handlers;

public class DeletePlatformCommandHandler : IRequestHandler<DeletePlatformCommand>
{
    private readonly IUnitOfWork unitOfWork;

    public DeletePlatformCommandHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task Handle(DeletePlatformCommand request, CancellationToken cancellationToken)
    {
        var platform = await unitOfWork.PlatformRepository.GetByIdAsync(request.Id);

        if (platform == null)
        {
            throw new EntityNotFoundException($"Platform with id {request.Id} not found.");
        }

        var gamesUsingPlatform = await unitOfWork.GameRepository.GetByPlatformIdAsync(request.Id);
        if (gamesUsingPlatform.Any())
        {
            throw new EntityInUseException($"Cannot delete platform with id {request.Id} because it is associated with existing games.");
        }

        unitOfWork.PlatformRepository.Delete(platform);
        await unitOfWork.SaveChangesAsync();
    }
}
