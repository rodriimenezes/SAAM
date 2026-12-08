using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SAAM.Models;

namespace SAAM.Data.Configurations
{
    public class TrackReviewConfiguration : IEntityTypeConfiguration<TrackReview>
    {
        public void Configure(EntityTypeBuilder<TrackReview> builder)
        {
            builder.HasOne(r => r.User)
                   .WithMany(u => u.TrackReviews)
                   .HasForeignKey(r => r.UserId);

            builder.HasOne(r => r.Track)
                   .WithMany(t => t.TrackReviews)
                   .HasForeignKey(r => r.TrackId);

            builder.HasIndex(r => new { r.UserId, r.TrackId })
                   .IsUnique();
        }
    }
}