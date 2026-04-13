using Movies_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies_Infrastructure.Data.Configurations
{
    // Infrastructure/Data/Configurations/MovieConfiguration.cs
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.Synopsis)
                .HasMaxLength(2000);

            builder.Property(m => m.Genre)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(m => m.Director)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.ImageUrl)
                .HasMaxLength(500);

            builder.Property(m => m.ReleaseYear)
                .IsRequired();

            builder.Property(m => m.AverageRating)
                .HasDefaultValue(0);

            // Un Movie a plusieurs Reviews
            builder.HasMany(m => m.Reviews)
                .WithOne(r => r.Movie)
                .HasForeignKey(r => r.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
