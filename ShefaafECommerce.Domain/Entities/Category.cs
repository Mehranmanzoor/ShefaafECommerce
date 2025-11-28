using System;
using System.Collections.Generic;

namespace ShefaafECommerce.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Slug { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }

        // Navigation properties
        public ICollection<Product> Products { get; set; }

        public Category()
        {
            Products = new HashSet<Product>();
            IsActive = true;
        }
    }
}
