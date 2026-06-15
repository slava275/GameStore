using GameStore.Application.Features.Games.Commands;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Handlers;

public class UpdateGameCommandHandler : IRequestHandler<UpdateGameCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateGameCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateGameCommand request, CancellationToken cancellationToken)
    {
        var existingGame = await _unitOfWork.GameRepository.GetByIdWithRelationsAsync(request.Game.Id);
        if (existingGame == null)
        {
            throw new EntityNotFoundException($"Game with ID '{request.Game.Id}' not found.");
        }

        existingGame.Name = request.Game.Name;
        existingGame.Description = request.Game.Description;

        if (!string.IsNullOrWhiteSpace(request.Game.Key) && request.Game.Key != existingGame.Key)
        {
            existingGame.Key = request.Game.Key;
        }

        if (request.Genres != null)
        {
            existingGame.GameGenres.Clear();

            foreach (var genreId in request.Genres)
            {
                existingGame.GameGenres.Add(new GameGenre { GameId = existingGame.Id, GenreId = genreId });
            }
        }

        if (request.Platforms != null)
        {
            existingGame.GamePlatforms.Clear();

            foreach (var platformId in request.Platforms)
            {
                existingGame.GamePlatforms.Add(new GamePlatform { GameId = existingGame.Id, PlatformId = platformId });
            }
        }

        _unitOfWork.GameRepository.Update(existingGame);
        await _unitOfWork.SaveChangesAsync();
    }
}