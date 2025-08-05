using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Product;
using QuitQEcommerce.Models.DTOs.User;

namespace QuitQEcommerce.Mappers
{
    public class UserProductProfile: Profile
    {
        public UserProductProfile()
        {
            // User Mappings
            CreateMap<User, UserProfileDTO>()
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.PeopleStatusMaster != null ? src.PeopleStatusMaster.StatusName : string.Empty));
            CreateMap<UpdateUserDTO, User>()
                .ForMember(dest => dest.PeopleStatusMaster, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.Carts, opt => opt.Ignore())
                .ForMember(dest => dest.Orders, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); // Only map non-null properties

            // Product Mappings
            CreateMap<Product, AddProductDTO>().ReverseMap();
            CreateMap<Product, UpdateProductDTO>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); // Only map non-null properties

            CreateMap<Product, ProductDetailsDTO>()
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Seller != null ? src.Seller.SellerName : string.Empty))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CategoryMaster != null ? src.CategoryMaster.CategoryName : string.Empty))
                .ForMember(dest => dest.ProductStatusName, opt => opt.MapFrom(src => src.ProductStatusMaster != null ? src.ProductStatusMaster.StatusName : string.Empty))
                .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.ProductImages != null ? src.ProductImages.Select(pi => pi.ImageUrl).ToList() : new List<string>()));

            CreateMap<Product, ProductSearchResponseDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CategoryMaster != null ? src.CategoryMaster.CategoryName : string.Empty))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Seller != null ? src.Seller.SellerName : string.Empty));

            CreateMap<ProductImages, AddProductImageDTO>().ReverseMap();
        }
    }
}
