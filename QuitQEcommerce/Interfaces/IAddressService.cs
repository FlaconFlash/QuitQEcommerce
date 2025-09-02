using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Region; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IAddressService
    {
        Task<AddressDTO> AddAddress(AddAddressDTO addressDTO);
        Task<AddressDTO> GetAddressById(int addressId);
        Task<ICollection<AddressDTO>> GetAllAddresses(); 
        Task<AddressDTO> UpdateAddress(AddressDTO addressDTO);
        Task<bool> DeleteAddress(int addressId);

        Task<ICollection<CountryDTO>> GetAllCountries();
        Task<ICollection<StateDTO>> GetStatesByCountry(int countryId);
        Task<ICollection<CityDTO>> GetCitiesByState(int stateId);

        Task<ICollection<AddressDTO>> GetAddressesByUserId(int userId);

        Task<CountryDTO> AddCountry(AddCountryDTO countryDTO);
        Task<CountryDTO> UpdateCountry(CountryDTO countryDTO);
        Task<bool> DeleteCountry(int id);

        Task<StateDTO> AddState(AddStateDTO stateDTO);
        Task<StateDTO> UpdateState(StateDTO stateDTO);
        Task<bool> DeleteState(int id);

        Task<CityDTO> AddCity(AddCityDTO cityDTO);
        Task<CityDTO> UpdateCity(CityDTO cityDTO);
        Task<bool> DeleteCity(int id);
    }
}