
using Microsoft.EntityFrameworkCore;

namespace AbayaStore.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<AdminUser> AdminUsers { get; set; }

        public DbSet<Customer> Customers { get; set; }
        
        public DbSet<Review> Reviews { get; set; }
    }
}
