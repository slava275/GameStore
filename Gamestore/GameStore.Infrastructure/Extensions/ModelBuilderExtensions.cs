using GameStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Infrastructure.Extensions;

public static class ModelBuilderExtensions
{
    public static void SeedData(this ModelBuilder modelBuilder)
    {
        var strategyId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var rpgId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var sportsId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var racesId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var actionId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        var adventureId = Guid.Parse("66666666-6666-6666-6666-666666666666");
        var puzzleId = Guid.Parse("77777777-7777-7777-7777-777777777777");

        modelBuilder.Entity<Platform>().HasData(
            new Platform { Id = Guid.Parse("aaaa0000-0000-0000-0000-000000000000"), Type = "Mobile" },
            new Platform { Id = Guid.Parse("bbbb0000-0000-0000-0000-000000000000"), Type = "Browser" },
            new Platform { Id = Guid.Parse("cccc0000-0000-0000-0000-000000000000"), Type = "Desktop" },
            new Platform { Id = Guid.Parse("dddd0000-0000-0000-0000-000000000000"), Type = "Console" }
        );

        modelBuilder.Entity<Genre>().HasData(
            // Basic genres
            new Genre { Id = strategyId, Name = "Strategy", ParentGenreId = null },
            new Genre { Id = rpgId, Name = "RPG", ParentGenreId = null },
            new Genre { Id = sportsId, Name = "Sports", ParentGenreId = null },
            new Genre { Id = racesId, Name = "Races", ParentGenreId = null },
            new Genre { Id = actionId, Name = "Action", ParentGenreId = null },
            new Genre { Id = adventureId, Name = "Adventure", ParentGenreId = null },
            new Genre { Id = puzzleId, Name = "Puzzle & Skill", ParentGenreId = null },

            // Subgenres of Strategy
            new Genre { Id = Guid.NewGuid(), Name = "RTS", ParentGenreId = strategyId },
            new Genre { Id = Guid.NewGuid(), Name = "TBS", ParentGenreId = strategyId },

            // Subgenres of Races
            new Genre { Id = Guid.NewGuid(), Name = "Rally", ParentGenreId = racesId },
            new Genre { Id = Guid.NewGuid(), Name = "Arcade", ParentGenreId = racesId },
            new Genre { Id = Guid.NewGuid(), Name = "Formula", ParentGenreId = racesId },
            new Genre { Id = Guid.NewGuid(), Name = "Off-road", ParentGenreId = racesId },

            // Subgenres of Action
            new Genre { Id = Guid.NewGuid(), Name = "FPS", ParentGenreId = actionId },
            new Genre { Id = Guid.NewGuid(), Name = "TPS", ParentGenreId = actionId }
        );
    }
}
