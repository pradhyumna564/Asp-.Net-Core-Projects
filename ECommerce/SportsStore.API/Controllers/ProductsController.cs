using Microsoft.AspNetCore.Mvc;
using SportsStore.Core.Entities;
using SportsStore.Core.Interfaces;
using SportsStore.API.Extensions;
using SportsStore.API.Errors;
using SportsStore.API.DTOS;
using SportsStore.Core.Specifications;

namespace SportsStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repo;
        public ProductsController(IProductRepository productRepositary)
        {
            this._repo = productRepositary;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetProduct()
        {
            var products = await _repo.GetProductsAsync();

            return Ok(products.Select(p => p.ToDto()).ToList());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _repo.GetProductByIdAsync(id);

            if(product == null)
            {
                return NotFound(new ApiResponse(404));
            }

            return Ok(product.ToDto());
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetProductBrand()
        {
            var productBrands = await _repo.GetProductBrandsAsync();

            return Ok(productBrands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<ProductType>>> GetProductType()
        {
            var productTypes = await _repo.GetProductTypesAsync();
            return Ok(productTypes);
        }

        public async Task<ActionResult<Pagination<ProductToReturnDto>>> GetProducts([FromQuery] ProductQueryParams queryParams)
        {
           (IReadOnlyList < Product > products, int count) = await _repo.GetProductsAsync(queryParams);

            var data = products.Select(p => p.ToDto()).ToList();
            var pagination = new Pagination<ProductToReturnDto>
            {
                PageIndex = queryParams.PageIndex,
                PageSize = queryParams.PageSize,
                Count = count,
                Data = data
            };
            return Ok(pagination);
        }

    }
}
