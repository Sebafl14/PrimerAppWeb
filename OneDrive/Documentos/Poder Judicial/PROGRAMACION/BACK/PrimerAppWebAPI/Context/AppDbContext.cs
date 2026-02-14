using Microsoft.EntityFrameworkCore;

namespace PrimerAppWebAPI.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Entities.Laptop> Laptops { get; set; }
    }
}
