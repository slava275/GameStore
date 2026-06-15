using AutoMapper;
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

public class CreateGenreCommandHandler : IRequestHandler<CreateGenreCommand, Guid>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public CreateGenreCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Guid> Handle(CreateGenreCommand request, CancellationToken cancellationToken)
    {
        var existingGenre = await unitOfWork.GenreRepository.GetByNameAsync(request.Genre.Name);
        if (existingGenre != null)
        {
            throw new RecordAlreadyExistsException("Genre with the same name already exists.");
        }

        var genre = mapper.Map<Genre>(request.Genre);

        await unitOfWork.GenreRepository.AddAsync(genre);
        await unitOfWork.SaveChangesAsync();

        return genre.Id;
    }
}
