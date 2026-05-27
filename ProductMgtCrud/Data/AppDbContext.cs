using Microsoft.EntityFrameworkCore;
using ProductMgtCrud.Entity;

namespace ProductMgtCrud.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {
            
        }
        public DbSet<Product>Products { get; set; }
    }
}
