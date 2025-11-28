using ShefaafECommerce.Application.DTOs.Product;

public class ProductResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Sku { get; set; }
        public decimal Weight { get; set; }
        public string WeightUnit { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<ProductImageResponseDto> Images { get; set; }
        public string PrimaryImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }