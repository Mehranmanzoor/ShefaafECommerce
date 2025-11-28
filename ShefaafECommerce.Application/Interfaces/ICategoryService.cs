using ShefaafECommerce.Application.DTOs.Category;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryResponseDto>> GetAllCategoriesAsync(bool activeOnly = true);
        Task<CategoryResponseDto> GetCategoryByIdAsync(Guid id);
        Task<CategoryResponseDto> CreateCategoryAsync(CategoryCreateDto dto);
        Task<CategoryResponseDto> UpdateCategoryAsync(Guid id, CategoryUpdateDto dto);
        Task<bool> DeleteCategoryAsync(Guid id);
        Task<bool> ToggleActiveStatusAsync(Guid id);
    }
}
