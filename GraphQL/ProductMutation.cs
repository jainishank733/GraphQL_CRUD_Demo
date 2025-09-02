using Microsoft.EntityFrameworkCore;

namespace GraphQL_CRUD_Demo;

public class ProductMutation
{
    // CREATE
    public async Task<Product> AddProduct(string name, double price, [Service] AppDbContext db)
    {
        var product = new Product { Name = name, Price = price };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

    // UPDATE
    public async Task<Product?> UpdateProduct(int id, string? name, double? price, [Service] AppDbContext db)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return null;

        if (!string.IsNullOrEmpty(name)) product.Name = name;
        if (price.HasValue) product.Price = price.Value;

        await db.SaveChangesAsync();
        return product;
    }

    // DELETE
    public async Task<bool> DeleteProduct(int id, [Service] AppDbContext db)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return false;

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return true;
    }
}
