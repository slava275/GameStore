using GameStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Infrastructure.Configurations;

public class GameGenreEntityConfiguration : IEntityTypeConfiguration<GameGenre>
{
    public void Configure(EntityTypeBuilder<GameGenre> builder)
    {
        builder.HasKey(gg => new { gg.GameId, gg.GenreId });

        builder.HasOne<Game>()
                .WithMany()
                .HasForeignKey(gg => gg.GameId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Genre>()
                .WithMany()
                .HasForeignKey(gg => gg.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
    }
}
