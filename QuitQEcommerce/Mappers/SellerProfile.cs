using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Seller;

namespace QuitQEcommerce.Mappers
{
    public class SellerProfile : Profile
    {
        public SellerProfile()
        {
            // Seller Mappings
            CreateMap<Seller, SellerProfileDTO>()
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.PeopleStatusMaster != null ? src.PeopleStatusMaster.StatusName : string.Empty));
            CreateMap<UpdateSellerDTO, Seller>()
                .ForMember(dest => dest.PeopleStatusMaster, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.Products, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); // Only map non-null properties
        }
    }
}
