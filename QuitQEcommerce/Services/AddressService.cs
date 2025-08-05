using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;

namespace QuitQEcommerce.Services
{
    public class AddressService : IAddressService
    {
        //hold references to other components
        private readonly IAddressRepository _addressRepository;
        private readonly ICityMasterRepository _cityRepository;
        private readonly IStateMasterRepository _stateRepository;
        private readonly ICountryMasterRepository _countryRepository;
        private readonly IMapper _mapper;


        //dependency injection
        public AddressService(IAddressRepository addressRepository,
                              ICityMasterRepository cityRepository,
                              IStateMasterRepository stateRepository,
                              ICountryMasterRepository countryRepository,
                              IMapper mapper)
        {
            _addressRepository = addressRepository;
            _cityRepository = cityRepository;
            _stateRepository = stateRepository;
            _countryRepository = countryRepository;
            _mapper = mapper;
        }
        //adds a new address
        public async Task<AddressDTO> AddAddress(AddAddressDTO addressDTO)
        {
            //finds the city using cityId
            var city = await _cityRepository.Get(addressDTO.CityId);
            if (city == null) throw new NoSuchEntityException($"City with ID {addressDTO.CityId} not found.");
            //convert the AddAddressDTO into an Address model 
            var address = _mapper.Map<Address>(addressDTO);
            var addedAddress = await _addressRepository.Add(address);
            if (addedAddress == null)
            {
                throw new Exception("Failed to add address.");
            }
            var addressWithDetails = await _addressRepository.Get(addedAddress.AddressId);
            return _mapper.Map<AddressDTO>(addressWithDetails);
        }

        public async Task<bool> DeleteAddress(int addressId)
        {
            var address = await _addressRepository.Delete(addressId);
            if (address == null)
            {
                throw new NoSuchEntityException($"Address with ID {addressId} not found.");
            }
            return true;
        }
        // retrieves all addresses in the system.
        public async Task<ICollection<AddressDTO>> GetAllAddresses()
        {
            var addresses = await _addressRepository.GetAll();
            if (addresses == null || !addresses.Any())
            {
                throw new NoEntriesInCollectionException("No addresses found.");
            }
            return _mapper.Map<ICollection<AddressDTO>>(addresses);
        }

        public async Task<ICollection<StatusDTO>> GetAllCountries()
        {
            var countries = await _countryRepository.GetAll();
            if (countries == null || !countries.Any())
            {
                throw new NoEntriesInCollectionException("No countries found.");
            }
            return _mapper.Map<ICollection<StatusDTO>>(countries);
        }

        public async Task<AddressDTO> GetAddressById(int addressId)
        {
            var address = await _addressRepository.Get(addressId);
            if (address == null)
            {
                throw new NoSuchEntityException($"Address with ID {addressId} not found.");
            }
            return _mapper.Map<AddressDTO>(address);
        }

        public async Task<ICollection<StatusDTO>> GetCitiesByState(int stateId)
        {
            // It fetches all city models from the database first.

            var cities = await _cityRepository.GetAll(); // Get all and filter
            var filteredCities = cities.Where(c => c.StateId == stateId).ToList();
            // Then, it filters these cities to include only those whose 'StateId' matches the provided 'stateId'.
            if (!filteredCities.Any())
            {
                throw new NoEntriesInCollectionException($"No cities found for state ID {stateId}.");
            }
            return _mapper.Map<ICollection<StatusDTO>>(filteredCities);
        }

        public async Task<ICollection<StatusDTO>> GetStatesByCountry(int countryId)
        {
            var states = await _stateRepository.GetAll(); // Get all and filter
            var filteredStates = states.Where(s => s.CountryId == countryId).ToList();
            if (!filteredStates.Any())
            {
                throw new NoEntriesInCollectionException($"No states found for country ID {countryId}.");
            }
            return _mapper.Map<ICollection<StatusDTO>>(filteredStates);
        }

        public async Task<AddressDTO> UpdateAddress(AddressDTO addressDTO)
        {
            var existingAddress = await _addressRepository.Get(addressDTO.AddressId);
            if (existingAddress == null)
            {
                throw new NoSuchEntityException($"Address with ID {addressDTO.AddressId} not found.");
            }
            _mapper.Map(addressDTO, existingAddress); // Map DTO to existing entity
            var updatedAddress = await _addressRepository.Update(existingAddress);
            if (updatedAddress == null)
            {
                throw new Exception("Failed to update address.");
            }
            var addressWithDetails = await _addressRepository.Get(updatedAddress.AddressId);
            return _mapper.Map<AddressDTO>(addressWithDetails);
        }
    }
}
