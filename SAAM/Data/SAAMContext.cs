using Microsoft.EntityFrameworkCore;
using SAAM.Models;

namespace SAAM.Data
{
    public class SAAMContext : DbContext
    {
        public SAAMContext(DbContextOptions<SAAMContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Album> Albums => Set<Album>();
        public DbSet<AlbumReview> AlbumReviews => Set<AlbumReview>();
        public DbSet<Track> Tracks => Set<Track>();
        public DbSet<TrackReview> TrackRankings => Set<TrackReview>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SAAMContext).Assembly);
        }
    }
}