using Microsoft.EntityFrameworkCore;
using VideoGameStoreAPI.Models;

namespace VideoGameStoreAPI.Data
{
    public class VideoGameStoreDBContext : DbContext
    {
        public VideoGameStoreDBContext(DbContextOptions<VideoGameStoreDBContext> options) 
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Item> Items { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure One-to-One relationship between User and Cart
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserCart)
                .WithOne(c => c.CartOwner)
                .HasForeignKey<Cart>(c => c.UserId);

            // Configure Many-to-Many relationship between Cart and Item
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithMany(i => i.Carts);
        }
    }
}