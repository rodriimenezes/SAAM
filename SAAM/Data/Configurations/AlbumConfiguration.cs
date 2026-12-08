using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAAM.Models;

namespace SAAM.Data.Configurations
{
    public class AlbumConfiguration : IEntityTypeConfiguration<Album>
    {
        public void Configure(EntityTypeBuilder<Album> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.SpotifyId)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasIndex(a => a.SpotifyId)
                   .IsUnique();

            builder.HasMany(a => a.Tracks)
                   .WithOne(t => t.Album)
                   .HasForeignKey(t => t.AlbumId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}