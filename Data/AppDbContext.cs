using Microsoft.EntityFrameworkCore;
using NoteJwtMvc.Models;

namespace NoteJwtMvc.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppUser> UsersTbl { get; set; } = null!;
        public DbSet<Note> Notes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>(e =>
            {
                e.ToTable("Users");
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.UserName).IsUnique();
                e.Property(x => x.UserName).IsRequired().HasMaxLength(64);
                e.Property(x => x.Email).HasMaxLength(256);
                e.Property(x => x.PasswordHash).IsRequired();
            });

            modelBuilder.Entity<Note>(e =>
            {
                e.ToTable("Notes");
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).IsRequired().HasMaxLength(200);
                e.Property(x => x.Content).IsRequired();
                e.HasOne(n => n.User)
                    .WithMany(u => u.Notes)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
