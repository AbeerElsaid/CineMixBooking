using CineMixBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineMixBooking.Data.Configurations;

public class MovieSubImageConfiguration : IEntityTypeConfiguration<MovieSubImage>
{
    public void Configure(EntityTypeBuilder<MovieSubImage> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Img)
               .IsRequired()
               .HasMaxLength(255);

        // One-to-Many: Movie -> SubImages
        builder.HasOne(s => s.Movie)
               .WithMany(m => m.SubImages)
               .HasForeignKey(s => s.MovieId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}