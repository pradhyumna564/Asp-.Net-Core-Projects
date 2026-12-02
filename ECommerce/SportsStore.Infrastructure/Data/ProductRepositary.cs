using Microsoft.EntityFrameworkCore;
using SportsStore.Core.Entities;
using SportsStore.Core.Interfaces;
using SportsStore.Core.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsStore.Infrastructure.Data
{
    public class ProductRepositary : IProductRepository
    {
        private readonly StoreContext _dbcontext;

        public ProductRepositary(StoreContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _dbcontext.Products.Include(p => p.ProductType).Include(p => p.ProductBrand).FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<IReadOnlyList<Product>> GetProductsAsync()
        {
            return await _dbcontext.Products.Include(p => p.ProductBrand).Include(p => p.ProductType).ToListAsync();
        }

        public async Task<IReadOnlyList<ProductBrand>> GetProductBrandsAsync()
        {
            return await _dbcontext.ProductBrands.ToListAsync();
        }

        public async Task<IReadOnlyList<ProductType>> GetProductTypesAsync()
        {
            return await _dbcontext.ProductTypes.ToListAsync();
        }

        public async Task<(IReadOnlyList<Product> Items, int count)> GetProductsAsync(ProductQueryParams p)
        {
            var query = _dbcontext.Products.Include(p => p.ProductBrand).Include(p => p.ProductType).AsQueryable();
            if (p.BrandId.HasValue)
            {
                query = query.Where(x=>x.ProductBrandId == p.BrandId);
            }
            if(p.TypeId.HasValue)
            {
                query = query.Where(x => x.ProductTypeId == p.TypeId);
            }
            if(!string.IsNullOrEmpty(p.Search))
            {
                query = query.Where(x=>x.Name.Contains(p.Search));
            }
            var count = await query.CountAsync();
            query = p.Sort switch
            {
                "priceAsc" => query.OrderBy(x => x.Price),
                "priceDesc" => query.OrderByDescending(x => x.Price),
                _ => query.OrderBy(x => x.Name)
            };
            var items = await query.Skip((p.PageIndex - 1) * p.PageSize).Take(p.PageSize).ToListAsync();
            return (items, count);
        }
    }
}
