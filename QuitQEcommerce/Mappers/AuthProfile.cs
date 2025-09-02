using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Authentication; 
using QuitQEcommerce.Models.DTOs.Auth; 

namespace QuitQEcommerce.Mappers
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<AuthUser, LoginResponseDTO>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.Token, opt => opt.Ignore())
                .ForMember(dest => dest.RefId, opt => opt.MapFrom(src => src.RefId)); 

            CreateMap<RegisterUserRequestDTO, User>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.AddressId))
                .ForMember(dest => dest.UserStatus, opt => opt.Ignore()) 
                .ForMember(dest => dest.Address, opt => opt.Ignore()) 
                .ForMember(dest => dest.PeopleStatusMaster, opt => opt.Ignore()) 
                .ForMember(dest => dest.Carts, opt => opt.Ignore()) 
                .ForMember(dest => dest.Orders, opt => opt.Ignore())
                .ForMember(dest => dest.UserRoles, opt => opt.Ignore());

            CreateMap<RegisterUserRequestDTO, AuthUser>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Password, opt => opt.Ignore()) 
                .ForMember(dest => dest.HashKey, opt => opt.Ignore()) 
                .ForMember(dest => dest.Role, opt => opt.Ignore()) 
                .ForMember(dest => dest.RefId, opt => opt.Ignore()); 

            CreateMap<RegisterSellerRequestDTO, Seller>()
                .ForMember(dest => dest.SellerId, opt => opt.Ignore()) 
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.SellerName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.AddressId))
                .ForMember(dest => dest.SellerStatus, opt => opt.Ignore()) 
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.PeopleStatusMaster, opt => opt.Ignore()) 
                .ForMember(dest => dest.Products, opt => opt.Ignore()); 

            CreateMap<RegisterSellerRequestDTO, AuthUser>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Password, opt => opt.Ignore()) 
                .ForMember(dest => dest.HashKey, opt => opt.Ignore()) 
                .ForMember(dest => dest.Role, opt => opt.Ignore()) 
                .ForMember(dest => dest.RefId, opt => opt.Ignore()); 

            CreateMap<RegisterAdminDTO, User>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.UserStatus, opt => opt.Ignore())
                .ForMember(dest => dest.AddressId, opt => opt.Ignore()) 
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.PeopleStatusMaster, opt => opt.Ignore())
                .ForMember(dest => dest.PhoneNumber, opt => opt.Ignore()) 
                .ForMember(dest => dest.Gender, opt => opt.Ignore())      
                .ForMember(dest => dest.Carts, opt => opt.Ignore())
                .ForMember(dest => dest.Orders, opt => opt.Ignore())
                .ForMember(dest => dest.UserRoles, opt => opt.Ignore());
        }
    }
}