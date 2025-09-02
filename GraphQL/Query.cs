using Microsoft.EntityFrameworkCore;

namespace GraphQL_CRUD_Demo;

public class Query
{
    public async Task<List<Product>> GetProducts([Service] AppDbContext db) =>
        await db.Products.ToListAsync();

    public async Task<Product?> GetProductById(int id, [Service] AppDbContext db) =>
        await db.Products.FirstOrDefaultAsync(p => p.Id == id);
}
