using CineMixBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineMixBooking.Data.Configurations;

public class MovieActorConfiguration : IEntityTypeConfiguration<MovieActor>
{
    public void Configure(EntityTypeBuilder<MovieActor> builder)
    {
        // Composite Primary Key
        builder.HasKey(ma => new { ma.MovieId, ma.ActorId });

        builder.HasOne(ma => ma.Movie)
               .WithMany(m => m.MovieActors)
               .HasForeignKey(ma => ma.MovieId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ma => ma.Actor)
               .WithMany(a => a.MovieActors)
               .HasForeignKey(ma => ma.ActorId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}