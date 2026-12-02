using SportsStore.Core.Entities;
using SportsStore.Core.Specifications;

namespace SportsStore.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> GetProductByIdAsync(int id);
        Task<IReadOnlyList<Product>> GetProductsAsync();
        Task<IReadOnlyList<ProductBrand>> GetProductBrandsAsync();
        Task<IReadOnlyList<ProductType>> GetProductTypesAsync();
        Task<(IReadOnlyList<Product>Items,int count)> GetProductsAsync(ProductQueryParams p);
    }
}
