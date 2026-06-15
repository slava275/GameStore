using GameStore.Application.Features.Games.Commands;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Handlers;

public class DeleteGameCommandHandler : IRequestHandler<DeleteGameCommand>
{
    private readonly IUnitOfWork unitOfWork;

    public DeleteGameCommandHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
        Game? game = await unitOfWork.GameRepository.GetByKeyAsync(request.GameKey);

        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key '{request.GameKey}' not found.");
        }

        unitOfWork.GameRepository.Delete(game);
        await unitOfWork.SaveChangesAsync();
    }
}
