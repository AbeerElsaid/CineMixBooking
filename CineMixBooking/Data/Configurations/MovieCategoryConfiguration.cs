using CineMixBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineMixBooking.Data.Configurations;

public class MovieCategoryConfiguration : IEntityTypeConfiguration<MovieCategory>
{
    public void Configure(EntityTypeBuilder<MovieCategory> builder)
    {
        // Composite Primary Key
        builder.HasKey(mc => new { mc.MovieId, mc.CategoryId });

        builder.HasOne(mc => mc.Movie)
               .WithMany(m => m.MovieCategories)
               .HasForeignKey(mc => mc.MovieId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mc => mc.Category)
               .WithMany(c => c.MovieCategories)
               .HasForeignKey(mc => mc.CategoryId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}