using core.Entities;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Data;

public class DagnysContext(DbContextOptions<DagnysContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}
