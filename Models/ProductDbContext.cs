using Microsoft.EntityFrameworkCore;

namespace AspCoreMvcWithEntityFramework2.Models
{
    public class ProductDbContext:DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
    }
}
