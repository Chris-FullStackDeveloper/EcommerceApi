using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Data
{
    public class ProductDbContext(DbContextOptions<Product> options) : DbContext(options)
    {
        //public DbSet<Product> Products { get; set; } non può essere nullable
        public DbSet<Product> Products => Set<Product>();
    }
}
