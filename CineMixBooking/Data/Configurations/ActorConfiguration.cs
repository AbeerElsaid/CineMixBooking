using CineMixBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineMixBooking.Data.Configurations;

public class ActorConfiguration : IEntityTypeConfiguration<Actor>
{
    public void Configure(EntityTypeBuilder<Actor> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.FirstName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(a => a.LastName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(a => a.Bio)
               .HasMaxLength(1000);

        builder.Property(a => a.News)
               .HasMaxLength(2000);

        builder.Property(a => a.Img)
               .IsRequired()
               .HasMaxLength(255);
    }
}