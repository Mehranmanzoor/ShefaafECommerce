namespace ShefaafECommerce.Application.DTOs.Product
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Sku { get; set; }
        public decimal Weight { get; set; }
        public string WeightUnit { get; set; }
        public Guid CategoryId { get; set; }
        public bool IsFeatured { get; set; }
    }
   
  
}
