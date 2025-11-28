using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShefaafECommerce.Application.DTOs.Category;
using ShefaafECommerce.Application.Interfaces;
using ShefaafECommerce.Domain.Entities;
using ShefaafECommerce.Infrastructure.Data;

namespace ShefaafECommerce.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CategoryResponseDto>> GetAllCategoriesAsync(bool activeOnly = true)
        {
            var query = _context.Categories.AsQueryable();

            if (activeOnly)
            {
                query = query.Where(c => c.IsActive);
            }

            var categories = await query
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var categoryDtos = new List<CategoryResponseDto>();

            foreach (var category in categories)
            {
                var productCount = await _context.Products
                    .CountAsync(p => p.CategoryId == category.Id);

                categoryDtos.Add(new CategoryResponseDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    Slug = category.Slug,
                    IsActive = category.IsActive,
                    DisplayOrder = category.DisplayOrder,
                    ProductCount = productCount
                });
            }

            return categoryDtos;
        }

        public async Task<CategoryResponseDto> GetCategoryByIdAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                throw new Exception("Category not found");

            var productCount = await _context.Products
                .CountAsync(p => p.CategoryId == category.Id);

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Slug = category.Slug,
                IsActive = category.IsActive,
                DisplayOrder = category.DisplayOrder,
                ProductCount = productCount
            };
        }

        public async Task<CategoryResponseDto> CreateCategoryAsync(CategoryCreateDto dto)
        {
            var category = _mapper.Map<Category>(dto);

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return await GetCategoryByIdAsync(category.Id);
        }

        public async Task<CategoryResponseDto> UpdateCategoryAsync(Guid id, CategoryUpdateDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                throw new Exception("Category not found");

            _mapper.Map(dto, category);
            await _context.SaveChangesAsync();

            return await GetCategoryByIdAsync(id);
        }

        public async Task<bool> DeleteCategoryAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return false;

            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
                throw new Exception("Cannot delete category with products");

            category.IsDeleted = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ToggleActiveStatusAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return false;

            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
