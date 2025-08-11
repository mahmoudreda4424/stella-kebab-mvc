using Microsoft.EntityFrameworkCore;
using stella_kebab_mvc.Models;

namespace stella_kebab_mvc.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<LoyaltyCard> LoyaltyCards { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; } // جدول وسيط

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // علاقة User -> LoyaltyCard (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.LoyaltyCard)
                .WithOne(lc => lc.User)
                .HasForeignKey<LoyaltyCard>(lc => lc.UserId);

            // علاقة User -> Orders (One-to-Many)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId);

            // علاقة Order -> OrderItem (One-to-Many)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);

            // علاقة MenuItem -> OrderItem (One-to-Many)
            modelBuilder.Entity<MenuItem>()
                .HasMany(mi => mi.OrderItems)
                .WithOne(oi => oi.MenuItem)
                .HasForeignKey(oi => oi.MenuItemId);
        }
    }
}
