using Microsoft.EntityFrameworkCore;

namespace GraphQL_CRUD_Demo;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;       // keep string, no max needed
    public double Price { get; set; }               // change decimal -> double
}

