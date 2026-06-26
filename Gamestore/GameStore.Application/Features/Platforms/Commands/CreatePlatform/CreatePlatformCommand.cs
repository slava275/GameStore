using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Features.Platforms.Commands.CreatePlatform;

public record CreatePlatformCommand(PlatformCreateFields Platform) : IRequest<Guid>;

public record PlatformCreateFields(string Type);
