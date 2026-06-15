using GameStore.Application.Features.Genres.Commands;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Handlers;

public class DeleteGenreCommandHandler : IRequestHandler<DeleteGenreCommand>
{
    private readonly IUnitOfWork unitOfWork;

    public DeleteGenreCommandHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteGenreCommand request, CancellationToken cancellationToken)
    {
        Genre? genre = await unitOfWork.GenreRepository.GetByIdAsync(request.Id);

        if (genre == null)
        {
            throw new EntityNotFoundException($"Genre with id {request.Id} not found.");
        }

        var gamesWithGenre = await unitOfWork.GameRepository.GetByGenreIdAsync(request.Id);
        if (gamesWithGenre.Any())
        {
            throw new EntityInUseException($"Cannot delete genre with id {request.Id} because it is associated with existing games.");
        }

        var childGenres = await unitOfWork.GenreRepository.GetByParentGenreIdAsync(request.Id);
        if (childGenres != null && childGenres.Any())
        {
            throw new EntityInUseException($"Cannot delete genre with id {request.Id} because it has child genres.");
        }

        unitOfWork.GenreRepository.Delete(genre);
        await unitOfWork.SaveChangesAsync();
    }
}
