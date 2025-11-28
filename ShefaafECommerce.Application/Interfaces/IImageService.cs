using Microsoft.AspNetCore.Http;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface IImageService
    {
        Task<(string ImageUrl, string PublicId)> UploadImageAsync(IFormFile file, string folder = "products");
        Task<bool> DeleteImageAsync(string publicId);
        Task<List<(string ImageUrl, string PublicId)>> UploadMultipleImagesAsync(List<IFormFile> files, string folder = "products");
    }
}
