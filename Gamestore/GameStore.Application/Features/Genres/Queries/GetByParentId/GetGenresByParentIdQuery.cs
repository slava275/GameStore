using GameStore.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Queries.GetByParentId;

public record GetGenresByParentIdQuery(Guid ParentId) : IRequest<IEnumerable<GenreResponseDTO>>;
