using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieManagement.Domain.Movies;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Configurations;

public sealed class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
       builder.ToTable("movies");
       builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
             .IsRequired()
             .HasMaxLength(200);

        builder.Property(x => x.Director)
               .IsRequired()
               .HasMaxLength(100);
        builder.Property(m => m.Synopsis).HasMaxLength(2000);


        builder.Property(m => m.Genre).HasConversion<string>()
            .HasMaxLength(40);
    }
}
