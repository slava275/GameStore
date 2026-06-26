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

public class GenreEntityConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.HasKey(g => g.Id);
        builder.HasIndex(g => g.Name)
                .IsUnique();

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder .HasOne<Genre>()
                .WithMany()
                .HasForeignKey(g => g.ParentGenreId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
    }
}
