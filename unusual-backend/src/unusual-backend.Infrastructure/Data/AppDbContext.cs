using Microsoft.EntityFrameworkCore;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }
        public DbSet<User> Users => Set<User>();
        public DbSet<Deck> Decks => Set<Deck>();
        public DbSet<Word> Words => Set<Word>();
        public DbSet<StudyRecord> StudyRecords => Set<StudyRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.HasPostgresExtension("uuid-ossp");

            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<StudyRecord>()
                .HasIndex(x => new { x.UserId, x.WordId })
                .IsUnique();

            modelBuilder.Entity<Deck>()
                .HasIndex(x => new { x.AuthorId, x.IsPublic });

            modelBuilder.Entity<Word>()
                .HasIndex(x => x.DeckId);

            modelBuilder.Entity<StudyRecord>()
                .HasIndex(x => new { x.UserId, x.NextReviewDate });
        }

    }
}
