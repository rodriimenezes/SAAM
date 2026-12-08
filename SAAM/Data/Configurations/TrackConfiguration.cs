using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAAM.Models;

namespace SAAM.Data.Configurations
{
    public class TrackConfiguration : IEntityTypeConfiguration<Track>
    {
        public void Configure(EntityTypeBuilder<Track> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.SpotifyId)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasIndex(t => t.SpotifyId)
                   .IsUnique();
        }
    }
}