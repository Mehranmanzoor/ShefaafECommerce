using System;
using System.Collections.Generic;
using ShefaafECommerce.Domain.Enums;

namespace ShefaafECommerce.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }

        // Navigation properties
        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; }

        public User()
        {
            CartItems = new HashSet<CartItem>();
            Orders = new HashSet<Order>();
            RefreshTokens = new HashSet<RefreshToken>();
            IsActive = true;
            Role = UserRole.Customer;
        }
    }
}
