using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Genres.Commands.DeleteGenre;

public record DeleteGenreCommand(Guid Id) : IRequest;
