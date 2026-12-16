using CineMixBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineMixBooking.Data.Configurations;

public class CinemaConfiguration : IEntityTypeConfiguration<Cinema>
{
    public void Configure(EntityTypeBuilder<Cinema> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(c => c.Description)
               .HasMaxLength(500);

        builder.Property(c => c.Address)
               .HasMaxLength(250);

        builder.Property(c => c.Img)
               .IsRequired()
               .HasMaxLength(255);
    }
}