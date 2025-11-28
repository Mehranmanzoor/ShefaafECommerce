using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ShefaafECommerce.Application.DTOs.Admin;
using ShefaafECommerce.Application.DTOs.Product;
using ShefaafECommerce.Application.Interfaces;
using ShefaafECommerce.Domain.Entities;
using ShefaafECommerce.Infrastructure.Data;

namespace ShefaafECommerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IImageService _imageService;

        public ProductService(ApplicationDbContext context, IMapper mapper, IImageService imageService)
        {
            _context = context;
            _mapper = mapper;
            _imageService = imageService;
        }

        public async Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto)
        {
            var category = await _context.Categories.FindAsync(dto.CategoryId);
            if (category == null)
                throw new Exception("Category not found");

            var existingSku = await _context.Products.AnyAsync(p => p.Sku == dto.Sku);
            if (existingSku)
                throw new Exception("Product with this SKU already exists");

            var product = _mapper.Map<Product>(dto);
            
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(product.Id);
        }

        public async Task<ProductResponseDto> UpdateProductAsync(Guid id, ProductUpdateDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                throw new Exception("Product not found");

            var existingSku = await _context.Products.AnyAsync(p => p.Sku == dto.Sku && p.Id != id);
            if (existingSku)
                throw new Exception("Product with this SKU already exists");

            _mapper.Map(dto, product);
            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(id);
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return false;

            // Delete images from Cloudinary
            foreach (var image in product.Images)
            {
                await _imageService.DeleteImageAsync(image.PublicId);
            }

            product.IsDeleted = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateStockAsync(Guid id, int stock)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            product.Stock = stock;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ToggleActiveStatusAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            product.IsActive = !product.IsActive;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<ProductImageResponseDto>> UploadProductImagesAsync(Guid productId, List<IFormFile> images)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                throw new Exception("Product not found");

            var uploadResults = await _imageService.UploadMultipleImagesAsync(images, "products");
            var productImages = new List<ProductImage>();

            var currentMaxOrder = await _context.ProductImages
                .Where(pi => pi.ProductId == productId)
                .MaxAsync(pi => (int?)pi.DisplayOrder) ?? 0;

            for (int i = 0; i < uploadResults.Count; i++)
            {
                var productImage = new ProductImage
                {
                    ProductId = productId,
                    ImageUrl = uploadResults[i].ImageUrl,
                    PublicId = uploadResults[i].PublicId,
                    DisplayOrder = currentMaxOrder + i + 1,
                    IsPrimary = false
                };

                productImages.Add(productImage);
            }

            // If no primary image exists, set first as primary
            var hasPrimary = await _context.ProductImages.AnyAsync(pi => pi.ProductId == productId && pi.IsPrimary);
            if (!hasPrimary && productImages.Any())
            {
                productImages[0].IsPrimary = true;
            }

            _context.ProductImages.AddRange(productImages);
            await _context.SaveChangesAsync();

            return _mapper.Map<List<ProductImageResponseDto>>(productImages);
        }

        public async Task<bool> DeleteProductImageAsync(Guid productId, Guid imageId)
        {
            var image = await _context.ProductImages
                .FirstOrDefaultAsync(pi => pi.Id == imageId && pi.ProductId == productId);

            if (image == null)
                return false;

            await _imageService.DeleteImageAsync(image.PublicId);

            _context.ProductImages.Remove(image);

            // If deleted image was primary, set another as primary
            if (image.IsPrimary)
            {
                var nextImage = await _context.ProductImages
                    .Where(pi => pi.ProductId == productId)
                    .OrderBy(pi => pi.DisplayOrder)
                    .FirstOrDefaultAsync();

                if (nextImage != null)
                {
                    nextImage.IsPrimary = true;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetPrimaryImageAsync(Guid productId, Guid imageId)
        {
            var images = await _context.ProductImages
                .Where(pi => pi.ProductId == productId)
                .ToListAsync();

            var targetImage = images.FirstOrDefault(i => i.Id == imageId);
            if (targetImage == null)
                return false;

            foreach (var image in images)
            {
                image.IsPrimary = image.Id == imageId;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PaginatedResponseDto<ProductResponseDto>> GetProductsForAdminAsync(int page, int pageSize, string search = null, Guid? categoryId = null)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Sku.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var productDtos = _mapper.Map<List<ProductResponseDto>>(products);

            return new PaginatedResponseDto<ProductResponseDto>
            {
                Data = productDtos,
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                HasNextPage = page < totalPages,
                HasPreviousPage = page > 1
            };
        }

        public async Task<PaginatedResponseDto<ProductResponseDto>> GetProductsAsync(int page, int pageSize, string search = null, Guid? categoryId = null, bool activeOnly = true)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsQueryable();

            if (activeOnly)
            {
                query = query.Where(p => p.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var productDtos = _mapper.Map<List<ProductResponseDto>>(products);

            return new PaginatedResponseDto<ProductResponseDto>
            {
                Data = productDtos,
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                HasNextPage = page < totalPages,
                HasPreviousPage = page > 1
            };
        }

        public async Task<ProductResponseDto> GetProductByIdAsync(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new Exception("Product not found");

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task<List<ProductResponseDto>> GetFeaturedProductsAsync(int count = 10)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Where(p => p.IsFeatured && p.IsActive)
                .Take(count)
                .ToListAsync();

            return _mapper.Map<List<ProductResponseDto>>(products);
        }
    }
}
