using GameStore.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Queries.GetByGameKey;

public record GetPlatformsByGameKeyQuery(string GameKey) : IRequest<IEnumerable<PlatformResponseDTO>>;
