using GameStore.Application.DTOs;
using MediatR;

namespace GameStore.Application.Features.Games.Queries;

public record GetGamesByPlatformIdQuery(Guid PlatformId) : IRequest<IEnumerable<GameResponseDTO>>;