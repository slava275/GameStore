using GameStore.Application.Features.Games.Queries;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Handlers;

public class DownloadGameFileQueryHandler : IRequestHandler<DownloadGameFileQuery, (byte[] FileContents, string FileName)>
{
    private readonly IUnitOfWork unitOfWork;

    public DownloadGameFileQueryHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<(byte[] FileContents, string FileName)> Handle(DownloadGameFileQuery request, CancellationToken cancellationToken)
    {
        var game = await unitOfWork.GameRepository.GetByKeyAsync(request.GameKey);
        if (game == null)
        {
            throw new EntityNotFoundException($"Game with key '{request.GameKey}' not found.");
        }

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        var jsonString = JsonSerializer.Serialize(game, options);

        var fileContents = Encoding.UTF8.GetBytes(jsonString);
        string fileName = $"_{game.Name}.txt";

        return (fileContents, fileName);
    }
}
