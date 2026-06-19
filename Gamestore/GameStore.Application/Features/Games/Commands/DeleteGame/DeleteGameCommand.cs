using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Games.Commands.DeleteGame;

public record DeleteGameCommand(string GameKey) : IRequest;
