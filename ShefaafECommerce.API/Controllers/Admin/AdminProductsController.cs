using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShefaafECommerce.Application.DTOs.Product;
using ShefaafECommerce.Application.Interfaces;

namespace ShefaafECommerce.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/products")]
    public class AdminProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public AdminProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult> GetProducts(
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 20, 
            [FromQuery] string search = null, 
            [FromQuery] Guid? categoryId = null)
        {
            var products = await _productService.GetProductsForAdminAsync(page, pageSize, search, categoryId);
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetProduct(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct([FromBody] ProductCreateDto dto)
        {
            var product = await _productService.CreateProductAsync(dto);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductResponseDto>> UpdateProduct(Guid id, [FromBody] ProductUpdateDto dto)
        {
            var product = await _productService.UpdateProductAsync(id, dto);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(Guid id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok(new { message = "Product deleted successfully" });
        }

        [HttpPost("{id}/images")]
        public async Task<ActionResult> UploadImages(Guid id, [FromForm] List<IFormFile> images)
        {
            if (images == null || !images.Any())
                return BadRequest("No images provided");

            var uploadedImages = await _productService.UploadProductImagesAsync(id, images);
            return Ok(uploadedImages);
        }

        [HttpDelete("{id}/images/{imageId}")]
        public async Task<ActionResult> DeleteImage(Guid id, Guid imageId)
        {
            await _productService.DeleteProductImageAsync(id, imageId);
            return Ok(new { message = "Image deleted successfully" });
        }

        [HttpPatch("{id}/images/{imageId}/set-primary")]
        public async Task<ActionResult> SetPrimaryImage(Guid id, Guid imageId)
        {
            await _productService.SetPrimaryImageAsync(id, imageId);
            return Ok(new { message = "Primary image updated" });
        }

        [HttpPatch("{id}/stock")]
        public async Task<ActionResult> UpdateStock(Guid id, [FromBody] UpdateStockDto dto)
        {
            await _productService.UpdateStockAsync(id, dto.Stock);
            return Ok(new { message = "Stock updated successfully" });
        }

        [HttpPatch("{id}/toggle-active")]
        public async Task<ActionResult> ToggleActive(Guid id)
        {
            await _productService.ToggleActiveStatusAsync(id);
            return Ok(new { message = "Product status updated" });
        }
    }
}
