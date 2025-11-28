using System;
using System.Collections.Generic;

namespace ShefaafECommerce.Domain.Entities
{
    public class Product : BaseEntity
    {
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

        // Navigation properties
        public Category Category { get; set; }
        public ICollection<ProductImage> Images { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }

        public Product()
        {
            Images = new HashSet<ProductImage>();
            CartItems = new HashSet<CartItem>();
            OrderItems = new HashSet<OrderItem>();
            IsActive = true;
            IsFeatured = false;
        }
    }
}
