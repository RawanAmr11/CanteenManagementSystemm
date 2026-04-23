using Microsoft.EntityFrameworkCore;

namespace Canteen_Order_M.Models
{
    public class AppDbContext: DbContext
    {
        public DbSet<Order> Orders { get;set; }
        public DbSet<FoodItem> FoodItems { get;set; }
        public DbSet<Staff> Staffs { get;set; }
        public DbSet<User> Users { get;set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Staff)
                .WithOne(s => s.CreatedByUser)
                .HasForeignKey(s => s.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.FoodItems)
                .WithOne(u => u.CreatedByUser)
                .HasForeignKey(e => e.CreatedByUseId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
