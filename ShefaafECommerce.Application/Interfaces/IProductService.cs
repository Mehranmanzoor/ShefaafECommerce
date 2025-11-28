using ShefaafECommerce.Application.DTOs.Product;
using ShefaafECommerce.Application.DTOs.Admin;
using Microsoft.AspNetCore.Http;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface IProductService
    {
        // Admin operations
        Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto);
        Task<ProductResponseDto> UpdateProductAsync(Guid id, ProductUpdateDto dto);
        Task<bool> DeleteProductAsync(Guid id);
        Task<bool> UpdateStockAsync(Guid id, int stock);
        Task<bool> ToggleActiveStatusAsync(Guid id);
        Task<List<ProductImageResponseDto>> UploadProductImagesAsync(Guid productId, List<IFormFile> images);
        Task<bool> DeleteProductImageAsync(Guid productId, Guid imageId);
        Task<bool> SetPrimaryImageAsync(Guid productId, Guid imageId);
        Task<PaginatedResponseDto<ProductResponseDto>> GetProductsForAdminAsync(int page, int pageSize, string search = null, Guid? categoryId = null);
        
        // Public operations
        Task<PaginatedResponseDto<ProductResponseDto>> GetProductsAsync(int page, int pageSize, string search = null, Guid? categoryId = null, bool activeOnly = true);
        Task<ProductResponseDto> GetProductByIdAsync(Guid id);
        Task<List<ProductResponseDto>> GetFeaturedProductsAsync(int count = 10);
    }
}
