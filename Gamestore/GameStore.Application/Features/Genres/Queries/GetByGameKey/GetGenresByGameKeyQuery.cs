using GameStore.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Queries.GetByGameKey;

public record GetGenresByGameKeyQuery(string GameKey) : IRequest<IEnumerable<GenreResponseDTO>>;
