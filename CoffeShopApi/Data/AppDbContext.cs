using CoffeShopApi.model;
using Microsoft.EntityFrameworkCore;

namespace CoffeShopApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customers> Customer { get; set; }

        public DbSet<Products> Product { get; set; }

        public DbSet<Suppliers> Supplier { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Suppliers>()
                .HasIndex(s => s.CompanyName)
                .IsUnique();
        }
    }
}
