using Microsoft.AspNetCore.Mvc;
using ShefaafECommerce.Application.DTOs.Product;
using ShefaafECommerce.Application.Interfaces;

namespace ShefaafECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult> GetProducts(
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 12, 
            [FromQuery] string search = null, 
            [FromQuery] Guid? categoryId = null)
        {
            var products = await _productService.GetProductsAsync(page, pageSize, search, categoryId);
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetProduct(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            return Ok(product);
        }

        [HttpGet("featured")]
        public async Task<ActionResult> GetFeaturedProducts([FromQuery] int count = 10)
        {
            var products = await _productService.GetFeaturedProductsAsync(count);
            return Ok(products);
        }
    }
}
