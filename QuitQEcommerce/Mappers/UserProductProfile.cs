using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Product;
using QuitQEcommerce.Models.DTOs.User;
using System.Collections.Generic;
using System.Linq;

namespace QuitQEcommerce.Mappers
{
    public class UserProductProfile : Profile
    {
        public UserProductProfile()
        {
            CreateMap<User, UserProfileDTO>()
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.PeopleStatusMaster != null ? src.PeopleStatusMaster.StatusName : string.Empty));
            CreateMap<UpdateUserDTO, User>()
                .ForMember(dest => dest.PeopleStatusMaster, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.Carts, opt => opt.Ignore())
                .ForMember(dest => dest.Orders, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Product, AddProductDTO>().ReverseMap();

            CreateMap<UpdateProductDTO, Product>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<ProductImages, ProductImageDTO>();

            CreateMap<Product, ProductDetailsDTO>()
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Seller != null ? src.Seller.SellerName : string.Empty))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CategoryMaster != null ? src.CategoryMaster.CategoryName : string.Empty))
                .ForMember(dest => dest.ProductStatusName, opt => opt.MapFrom(src => src.ProductStatusMaster != null ? src.ProductStatusMaster.StatusName : string.Empty))
                .ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src => src.ProductImages));

            CreateMap<Product, ProductSearchResponseDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CategoryMaster != null ? src.CategoryMaster.CategoryName : string.Empty))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Seller != null ? src.Seller.SellerName : string.Empty));
            CreateMap<ProductImages, AddProductImageDTO>().ReverseMap();
        }
    }
}