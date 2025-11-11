using Microsoft.EntityFrameworkCore;
using AdventurePhotos.Web.Models;

namespace AdventurePhotos.Web.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Photo> Photos { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de claves primarias
            modelBuilder.Entity<User>().HasKey(u => u.Id);
            modelBuilder.Entity<Photo>().HasKey(p => p.Id);
            modelBuilder.Entity<Comment>().HasKey(c => c.Id);

            // Relaciones
            modelBuilder.Entity<Photo>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict); // 👈 CAMBIASTE ESTO

            modelBuilder.Entity<Comment>()
                .HasOne<Photo>()
                .WithMany()
                .HasForeignKey(c => c.PhotoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Comment>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
} 

