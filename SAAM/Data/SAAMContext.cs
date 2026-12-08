using Microsoft.EntityFrameworkCore;
using SAAM.Models;

namespace SAAM.Data
{
    public class SAAMContext : DbContext
    {
        public SAAMContext(DbContextOptions<SAAMContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<AlbumReview> AlbumReviews { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<TrackReview> TrackRankings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AlbumReview>(entity =>
            {
                entity.HasOne(r => r.User)
                      .WithMany(u => u.AlbumReviews)
                      .HasForeignKey(r => r.UserId);

                entity.HasOne(r => r.Album)
                      .WithMany(a => a.AlbumReviews)
                      .HasForeignKey(r => r.AlbumId);
            });

            modelBuilder.Entity<TrackReview>(entity =>
            {
                entity.HasOne(r => r.User)
                      .WithMany(u => u.TrackReviews)
                      .HasForeignKey(r => r.UserId);

                entity.HasOne(r => r.Track)
                      .WithMany(t => t.TrackReviews)
                      .HasForeignKey(r => r.TrackId);
            });
        }
    }
}
