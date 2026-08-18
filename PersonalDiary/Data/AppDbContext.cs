using Microsoft.EntityFrameworkCore;

namespace PersonalDiary.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<DiaryEntry> DiaryEntries { get; set; } = null!;
        public DbSet<Tag> Tags { get; set; } = null!;
        public DbSet<DiaryEntryTag> DiaryEntryTags { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Jedinstvenost korisničkog imena
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // User -> DiaryEntry kaskadno brisanje
            modelBuilder.Entity<DiaryEntry>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tag>()
                .HasOne(tag => tag.User)
                .WithMany()
                .HasForeignKey(tag => tag.UserId)
                // Avoid SQL Server's multiple-cascade-path restriction through
                // DiaryEntries -> DiaryEntryTags. Tags are reusable user data.
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Tag>()
                .Property(tag => tag.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Tag>()
                .HasIndex(tag => new { tag.UserId, tag.Name })
                .IsUnique();

            modelBuilder.Entity<DiaryEntryTag>()
                .HasKey(entryTag => new { entryTag.DiaryEntryId, entryTag.TagId });

            modelBuilder.Entity<DiaryEntryTag>()
                .HasOne(entryTag => entryTag.DiaryEntry)
                .WithMany(entry => entry.EntryTags)
                .HasForeignKey(entryTag => entryTag.DiaryEntryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DiaryEntryTag>()
                .HasOne(entryTag => entryTag.Tag)
                .WithMany(tag => tag.EntryTags)
                .HasForeignKey(entryTag => entryTag.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
