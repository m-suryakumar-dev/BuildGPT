
using LearnGPT.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnGPT.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserCredential> UserCredentials { get; set; }
        public DbSet<Conversation> Conversations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User - UserCredential (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserCredential)
                .WithOne(c => c.User)
                .HasForeignKey<UserCredential>(c => c.UserId);

            // User - Conversation (One-to-Many)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Conversations)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
                      
            base.OnModelCreating(modelBuilder);
        }
    }
}
