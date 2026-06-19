using GameStore.Application.DTOs;
using MediatR;

namespace GameStore.Application.Features.Games.Queries.GetByPlatformId;

public record GetGamesByPlatformIdQuery(Guid PlatformId) : IRequest<IEnumerable<GameResponseDTO>>;