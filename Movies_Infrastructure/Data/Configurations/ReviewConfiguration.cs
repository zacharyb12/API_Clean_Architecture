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
    // Infrastructure/Data/Configurations/ReviewConfiguration.cs
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Rating)
                .IsRequired();

            builder.Property(r => r.Comment)
                .HasMaxLength(1000);

            builder.Property(r => r.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            // Pas besoin de redéfinir les relations ici,
            // elles sont déjà configurées côté Movie et User.
            // Mais on peut ajouter des contraintes :
            builder.Property(r => r.UserId).IsRequired();
            builder.Property(r => r.MovieId).IsRequired();
        }
    }
}
