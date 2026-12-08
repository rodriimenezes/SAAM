using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAAM.Models;

namespace SAAM.Data.Configurations
{
    public class AlbumReviewConfiguration : IEntityTypeConfiguration<AlbumReview>
    {
        public void Configure(EntityTypeBuilder<AlbumReview> builder)
        {
            builder.HasOne(r => r.User)
                   .WithMany(u => u.AlbumReviews)
                   .HasForeignKey(r => r.UserId);

            builder.HasOne(r => r.Album)
                   .WithMany(a => a.AlbumReviews)
                   .HasForeignKey(r => r.AlbumId);

            builder.HasIndex(r => new { r.UserId, r.AlbumId })
                   .IsUnique();
        }
    }
}