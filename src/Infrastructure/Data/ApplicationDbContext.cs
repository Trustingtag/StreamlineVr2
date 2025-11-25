using Microsoft.EntityFrameworkCore;
using Projeto_Streamline.Core.Entities;

namespace Projeto_Streamline.Infrastructure.Data
{
    /// <summary>
    /// Database context for the application
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Computer> Computers { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Room entity
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RoomNumber)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.HasMany(e => e.Computers)
                    .WithOne(c => c.Room)
                    .HasForeignKey(c => c.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Computer entity
            modelBuilder.Entity<Computer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.HasMany(e => e.Messages)
                    .WithOne(m => m.Computer)
                    .HasForeignKey(m => m.ComputerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Message entity
            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text)
                    .IsRequired();
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
