using SportsStore.API.DTOS;
using SportsStore.Core.Entities;

namespace SportsStore.API.Extensions
{
    public static class ProductMappingExtensions
    {
        public static ProductToReturnDto ToDto(this Product product,string apiUrl)
        {
            return new ProductToReturnDto()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                PictureUrl = string.IsNullOrEmpty(product.PictureUrl) ? null : apiUrl + product.PictureUrl,
                ProductBrand = product.ProductBrand?.Name,
                ProductType = product.ProductType?.Name
            };
        }
    }
}
