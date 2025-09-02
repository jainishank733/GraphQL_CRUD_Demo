using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GraphQL_CRUD_Demo;

public class Query
{
    public async Task<List<Product>> GetProducts([Service] AppDbContext db) =>
        await db.Products.ToListAsync();
}
