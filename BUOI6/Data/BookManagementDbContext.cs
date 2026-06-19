using BUOI6.Models;
using Microsoft.EntityFrameworkCore;

namespace BUOI6.Data
{
    public class BookManagementDbContext : DbContext
    {
        public BookManagementDbContext(DbContextOptions<BookManagementDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<DishCategory_BIT242338> DishCategories_BIT242338 { get; set; }
        public DbSet<Dish_BIT242338> Dishes_BIT242338 { get; set; }
        public DbSet<DishImage_BIT242338> DishImages_BIT242338 { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DishCategory_BIT242338>()
                .HasMany(c => c.Dishes)
                .WithOne(d => d.DishCategory)
                .HasForeignKey(d => d.DishCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Dish_BIT242338>()
                .HasMany(d => d.DishImages)
                .WithOne(i => i.Dish)
                .HasForeignKey(i => i.DishId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Dish_BIT242338>()
                .HasIndex(d => new { d.Name, d.DishCategoryId })
                .IsUnique();
        }
    }
}
