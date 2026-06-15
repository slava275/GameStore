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

public class UpdateGenreCommandHandler : IRequestHandler<UpdateGenreCommand>
{
    private readonly IUnitOfWork unitOfWork;

    public UpdateGenreCommandHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateGenreCommand request, CancellationToken cancellationToken)
    {
        var existingGenre = await unitOfWork.GenreRepository.GetByIdAsync(request.Genre.Id);

        if (existingGenre == null)
        {
            throw new EntityNotFoundException($"Genre with id {request.Genre.Id} not found.");
        }

        var existingRecord = await unitOfWork.GenreRepository.GetByNameAsync(request.Genre.Name);
        if (existingRecord != null && existingRecord.Id != request.Genre.Id)
        {
            throw new RecordAlreadyExistsException("Genre with the same name already exists.");
        }

        existingGenre.Name = request.Genre.Name;
        existingGenre.ParentGenreId = request.Genre.ParentGenreId;

        unitOfWork.GenreRepository.Update(existingGenre);
        await unitOfWork.SaveChangesAsync();
    }
}
