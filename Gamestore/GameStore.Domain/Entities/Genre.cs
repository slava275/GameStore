using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Domain.Entities;

public class Genre
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public Guid? ParentGenreId { get; set; }
    public ICollection<GameGenre> GameGenres { get; set; } = new List<GameGenre>();
}
