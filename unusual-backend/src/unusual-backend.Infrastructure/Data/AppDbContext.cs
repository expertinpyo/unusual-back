using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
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
        public DbSet<Language> Languages => Set<Language>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure all DateTime values are treated as UTC when reading/writing to PostgreSQL.
            // Prevents "Cannot write DateTime with Kind=Unspecified" errors from Npgsql 6+.
            var utcConverter = new ValueConverter<DateTime, DateTime>(
                v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime))
                        property.SetValueConverter(utcConverter);
                }
            }


            modelBuilder.HasPostgresExtension("uuid-ossp");

            modelBuilder.Entity<User>()
                .ToTable("users")
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<StudyRecord>()
                .ToTable("study_records")
                .HasIndex(x => new { x.UserId, x.WordId })
                .IsUnique();

            modelBuilder.Entity<Deck>()
                .ToTable("decks")
                .HasIndex(x => new { x.AuthorId, x.IsPublic });

            modelBuilder.Entity<Word>()
                .ToTable("words")
                .HasIndex(x => x.DeckId);

            modelBuilder.Entity<StudyRecord>()
                .HasIndex(x => new { x.UserId, x.NextReviewDate });

            // Language table
            modelBuilder.Entity<Language>(e =>
            {
                e.ToTable("languages");
                e.HasKey(l => l.Code);
                e.Property(l => l.Code).HasMaxLength(10);
                e.Property(l => l.Name).HasMaxLength(50);
                e.Property(l => l.FlagCode).HasMaxLength(10);

                e.HasData(
                    new Language("en", "English", "us"),
                    new Language("ko", "Korean", "kr"),
                    new Language("ja", "Japanese", "jp"),
                    new Language("zh", "Chinese", "cn"),
                    new Language("es", "Spanish", "es"),
                    new Language("fr", "French", "fr"),
                    new Language("de", "German", "de"),
                    new Language("pt", "Portuguese", "br"),
                    new Language("it", "Italian", "it"),
                    new Language("ru", "Russian", "ru"),
                    new Language("vi", "Vietnamese", "vn"),
                    new Language("th", "Thai", "th")
                );
            });
        }

    }
}
