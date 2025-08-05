using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;

namespace QuitQEcommerce.Interfaces
{
    public interface IAddressService
    {
        Task<AddressDTO> AddAddress(AddAddressDTO addressDTO);
        Task<AddressDTO> GetAddressById(int addressId);
        Task<ICollection<AddressDTO>> GetAllAddresses(); // For admin
        Task<AddressDTO> UpdateAddress(AddressDTO addressDTO);
        Task<bool> DeleteAddress(int addressId);

        // Location specific lookups
        Task<ICollection<StatusDTO>> GetAllCountries();
        Task<ICollection<StatusDTO>> GetStatesByCountry(int countryId);
        Task<ICollection<StatusDTO>> GetCitiesByState(int stateId);
    }
}
