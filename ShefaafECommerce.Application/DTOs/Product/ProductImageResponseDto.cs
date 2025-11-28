namespace ShefaafECommerce.Application.DTOs.Product
{


 public class ProductImageResponseDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; }
        public string PublicId { get; set; }
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
    }



}