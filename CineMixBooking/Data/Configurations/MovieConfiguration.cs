using CineMixBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineMixBooking.Data.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(m => m.Description)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(m => m.Price)
               .HasColumnType("decimal(18,2)");

        builder.Property(m => m.MainImg)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(m => m.TrailerUrl)
               .HasMaxLength(255);

        // One-to-Many: Cinema -> Movies
        builder.HasOne(m => m.Cinema)
               .WithMany(c => c.Movies)
               .HasForeignKey(m => m.CinemaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}