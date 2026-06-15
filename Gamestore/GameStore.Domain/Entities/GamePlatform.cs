using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Domain.Entities;

public class GamePlatform
{
    public Guid GameId { get; set; }
    public Game Game { get; set; } = null!;
    public Guid PlatformId { get; set; }
    public Platform Platform { get; set; } = null!;
}
