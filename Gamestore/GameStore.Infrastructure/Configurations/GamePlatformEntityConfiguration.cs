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

public class GamePlatformEntityConfiguration : IEntityTypeConfiguration<GamePlatform>
{
    public void Configure(EntityTypeBuilder<GamePlatform> builder)
    {
        builder.HasKey(gp => new { gp.GameId, gp.PlatformId });

        builder.HasOne<Game>()
                .WithMany()
                .HasForeignKey(gp => gp.GameId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Platform>()
                .WithMany()
                .HasForeignKey(gp => gp.PlatformId)
                .OnDelete(DeleteBehavior.Restrict);
    }
}
