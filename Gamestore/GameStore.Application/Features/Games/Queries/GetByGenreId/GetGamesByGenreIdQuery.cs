using GameStore.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Queries.GetByGenreId;

public record GetGamesByGenreIdQuery(Guid GenreId) : IRequest<IEnumerable<GameResponseDTO>>;
