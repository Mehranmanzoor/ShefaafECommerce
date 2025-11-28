using ShefaafECommerce.Application.DTOs.Auth;
using ShefaafECommerce.Application.DTOs.Category;
using ShefaafECommerce.Application.DTOs.Order;
using ShefaafECommerce.Application.DTOs.Product;
using ShefaafECommerce.Domain.Entities;

namespace ShefaafECommerce.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<RegisterDto, User>();

            // Product mappings
            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>();
            CreateMap<Product, ProductResponseDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.PrimaryImageUrl, opt => opt.MapFrom(src => 
                    src.Images.FirstOrDefault(i => i.IsPrimary).ImageUrl ?? 
                    src.Images.FirstOrDefault().ImageUrl));

            CreateMap<ProductImage, ProductImageResponseDto>();

            // Category mappings
            CreateMap<CategoryCreateDto, Category>()
                .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Name.ToLower().Replace(" ", "-")));
            CreateMap<CategoryUpdateDto, Category>()
                .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Name.ToLower().Replace(" ", "-")));
            CreateMap<Category, CategoryResponseDto>()
                .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count));

            // Order mappings
            CreateMap<Order, OrderResponseDto>();
            CreateMap<OrderItem, OrderItemResponseDto>();
        }
    }
}
