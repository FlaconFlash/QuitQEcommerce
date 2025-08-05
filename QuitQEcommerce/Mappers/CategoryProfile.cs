using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Category;
using QuitQEcommerce.Models.DTOs.Common;

namespace QuitQEcommerce.Mappers
{
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            CreateMap<CategoryMaster, CategoryDTO>()
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StatusMaster != null ? src.StatusMaster.StatusName : string.Empty));
            CreateMap<AddCategoryDTO, CategoryMaster>().ReverseMap();
            CreateMap<CategoryDTO, CategoryMaster>()
                .ForMember(dest => dest.StatusMaster, opt => opt.Ignore())
                .ForMember(dest => dest.Products, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); // Only map non-null properties

            // General Status DTO mappings for various status masters
            CreateMap<StatusMaster, StatusDTO>()
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.StatusId))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StatusName));
            CreateMap<PeopleStatusMaster, StatusDTO>()
                 .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.StatusId))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StatusName));
            CreateMap<ProductStatusMaster, StatusDTO>()
                 .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.StatusId))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StatusName));
            CreateMap<OrderStatusMaster, StatusDTO>()
                 .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.StatusId))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StatusName));
        }
    }
}
