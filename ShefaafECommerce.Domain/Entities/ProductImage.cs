using System;

namespace ShefaafECommerce.Domain.Entities
{
    public class ProductImage : BaseEntity
    {
        public string ImageUrl { get; set; }
        public string PublicId { get; set; }
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
        public Guid ProductId { get; set; }

        // Navigation properties
        public Product Product { get; set; }

        public ProductImage()
        {
            IsPrimary = false;
        }
    }
}
