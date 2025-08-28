using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Region; // Add this using directive
using System.Collections.Generic;
using System.Linq;

namespace QuitQEcommerce.Mappers
{
    public class AddressLocationProfile : Profile
    {
        public AddressLocationProfile()
        {
            // Address Mappings
            CreateMap<Address, AddAddressDTO>().ReverseMap();
            CreateMap<Address, AddressDTO>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.CityMaster != null ? src.CityMaster.CityName : string.Empty))
                .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.CityMaster != null && src.CityMaster.StateMaster != null ? src.CityMaster.StateMaster.StateName : string.Empty))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.CityMaster != null && src.CityMaster.StateMaster != null && src.CityMaster.StateMaster.CountryMaster != null ? src.CityMaster.StateMaster.CountryMaster.CountryName : string.Empty))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StatusMaster != null ? src.StatusMaster.StatusName : string.Empty));
            CreateMap<AddressDTO, Address>()
                .ForMember(dest => dest.CityMaster, opt => opt.Ignore())
                .ForMember(dest => dest.StatusMaster, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); // Only map non-null properties

            // Location Masters to StatusDTO
            CreateMap<CountryMaster, StatusDTO>()
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.CountryId))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.CountryName));
            CreateMap<StateMaster, StatusDTO>()
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.StateId))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.StateName));
            CreateMap<CityMaster, StatusDTO>()
                .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => src.CityId))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.CityName));

            CreateMap<CountryMaster, CountryDTO>();
            CreateMap<StateMaster, StateDTO>();
            CreateMap<CityMaster, CityDTO>();

            // NEW: Mappings for the new master location DTOs
            CreateMap<AddCountryDTO, CountryMaster>();
            CreateMap<AddStateDTO, StateMaster>();
            CreateMap<AddCityDTO, CityMaster>();
        }
    }
}