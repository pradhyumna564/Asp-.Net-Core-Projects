using SportsStore.Core.Entities;
using System.Text.Json;

namespace SportsStore.Infrastructure.Data
{
    public static class StoreContextSeed
    {
        public static async Task SeedAsync(StoreContext context)
        {
            if (!context.ProductBrands.Any())
            {
                var Json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data/SeedData/brands.json"));
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(Json, options);
                if (brands != null)
                {
                    context.AddRange(brands);
                    await context.SaveChangesAsync();
                }
            }

            if (!context.ProductTypes.Any())
            {
                var Json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data/SeedData/types.json"));
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var types = JsonSerializer.Deserialize<List<ProductType>>(Json, options);
                if (types != null)
                {
                    context.AddRange(types);
                    await context.SaveChangesAsync();
                }
            }

            if (!context.Products.Any())
            {
                var Json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data/SeedData/products.json"));
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var products = JsonSerializer.Deserialize<List<Product>>(Json, options);
                if (products != null)
                {
                    context.AddRange(products);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
