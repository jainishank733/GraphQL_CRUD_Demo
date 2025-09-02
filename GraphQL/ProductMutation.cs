using System.Threading.Tasks;

namespace GraphQL_CRUD_Demo;

public class ProductMutation
{
    public async Task<Product> AddProduct(string name, double price, [Service] AppDbContext db)
    {
        var product = new Product { Name = name, Price = price };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

}
