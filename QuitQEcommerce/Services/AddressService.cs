using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Region;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace QuitQEcommerce.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepository;
        private readonly ICityMasterRepository _cityRepository;
        private readonly IStateMasterRepository _stateRepository;
        private readonly ICountryMasterRepository _countryRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public AddressService(IAddressRepository addressRepository,
                              ICityMasterRepository cityRepository,
                              IStateMasterRepository stateRepository,
                              ICountryMasterRepository countryRepository,
                              IUserRepository userRepository,
                              IMapper mapper)
        {
            _addressRepository = addressRepository;
            _cityRepository = cityRepository;
            _stateRepository = stateRepository;
            _countryRepository = countryRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<AddressDTO> AddAddress(AddAddressDTO addressDTO)
        {
            var city = await _cityRepository.Get(addressDTO.CityId);
            if (city == null) throw new NoSuchEntityException($"City with ID {addressDTO.CityId} not found.");
            var address = _mapper.Map<Address>(addressDTO);
            var addedAddress = await _addressRepository.Add(address);
            if (addedAddress == null)
            {
                throw new Exception("Failed to add address.");
            }
            var addressWithDetails = await _addressRepository.Get(addedAddress.AddressId);
            return _mapper.Map<AddressDTO>(addressWithDetails);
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

        public async Task<ICollection<AddressDTO>> GetAllAddresses()
        {
            var addresses = await _addressRepository.GetAll();
            if (addresses == null || !addresses.Any())
            {
                throw new NoEntriesInCollectionException("No addresses found.");
            }
            return _mapper.Map<ICollection<AddressDTO>>(addresses);
        }

        public async Task<AddressDTO> UpdateAddress(AddressDTO addressDTO)
        {
            var existingAddress = await _addressRepository.Get(addressDTO.AddressId);
            if (existingAddress == null)
            {
                throw new NoSuchEntityException($"Address with ID {addressDTO.AddressId} not found.");
            }
            _mapper.Map(addressDTO, existingAddress);
            var updatedAddress = await _addressRepository.Update(existingAddress);
            if (updatedAddress == null)
            {
                throw new Exception("Failed to update address.");
            }
            var addressWithDetails = await _addressRepository.Get(updatedAddress.AddressId);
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

        public async Task<ICollection<CountryDTO>> GetAllCountries()
        {
            var countries = await _countryRepository.GetAll();
            if (countries == null || !countries.Any())
            {
                throw new NoEntriesInCollectionException("No countries found.");
            }
            return _mapper.Map<ICollection<CountryDTO>>(countries);
        }

        public async Task<ICollection<StateDTO>> GetStatesByCountry(int countryId)
        {
            var states = await _stateRepository.GetAll();
            var filteredStates = states.Where(s => s.CountryId == countryId).ToList();
            if (!filteredStates.Any())
            {
                throw new NoEntriesInCollectionException($"No states found for country ID {countryId}.");
            }
            return _mapper.Map<ICollection<StateDTO>>(filteredStates);
        }

        public async Task<ICollection<CityDTO>> GetCitiesByState(int stateId)
        {
            var cities = await _cityRepository.GetAll();
            var filteredCities = cities.Where(c => c.StateId == stateId).ToList();
            if (!filteredCities.Any())
            {
                throw new NoEntriesInCollectionException($"No cities found for state ID {stateId}.");
            }
            return _mapper.Map<ICollection<CityDTO>>(filteredCities);
        }

        public async Task<ICollection<AddressDTO>> GetAddressesByUserId(int userId)
        {
            var user = await _userRepository.Get(userId);
            if (user == null)
            {
                throw new NoSuchEntityException($"User with ID {userId} not found.");
            }
            if (user.AddressId == null || user.Address == null)
            {
                throw new NoEntriesInCollectionException($"No address found for user {userId}.");
            }
            var addresses = new List<Address> { user.Address };
            return _mapper.Map<ICollection<AddressDTO>>(addresses);
        }

        // NEW: Implementation for managing master location data
        public async Task<CountryDTO> AddCountry(AddCountryDTO countryDTO)
        {
            // Await the GetAll() call to get the in-memory collection first
            var allCountries = await _countryRepository.GetAll();

            var existingCountry = allCountries.FirstOrDefault(c => c.CountryName == countryDTO.CountryName);
            if (existingCountry != null)
            {
                throw new InvalidOperationException($"Country with name '{countryDTO.CountryName}' already exists.");
            }

            var country = _mapper.Map<CountryMaster>(countryDTO);
            country.Status = 1; // Set default status to Active
            var addedCountry = await _countryRepository.Add(country);
            return _mapper.Map<CountryDTO>(addedCountry);
        }

        public async Task<CountryDTO> UpdateCountry(CountryDTO countryDTO)
        {
            var existingCountry = await _countryRepository.Get(countryDTO.CountryId);
            if (existingCountry == null) throw new NoSuchEntityException($"Country with ID {countryDTO.CountryId} not found.");
            _mapper.Map(countryDTO, existingCountry);
            var updatedCountry = await _countryRepository.Update(existingCountry);
            return _mapper.Map<CountryDTO>(updatedCountry);
        }

        public async Task<bool> DeleteCountry(int id)
        {
            try
            {
                var country = await _countryRepository.Delete(id);
                if (country == null) throw new NoSuchEntityException($"Country with ID {id} not found.");
                return true;
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException("Cannot delete country because it has associated states. Please delete them first.");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<StateDTO> AddState(AddStateDTO stateDTO)
        {
            try
            {
                var existingCountry = await _countryRepository.Get(stateDTO.CountryId);
                if (existingCountry == null) throw new NoSuchEntityException($"Country with ID {stateDTO.CountryId} not found for this state.");

                var state = _mapper.Map<StateMaster>(stateDTO);
                state.Status = 1; // Set default status to Active
                var addedState = await _stateRepository.Add(state);
                return _mapper.Map<StateDTO>(addedState);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<StateDTO> UpdateState(StateDTO stateDTO)
        {
            var existingState = await _stateRepository.Get(stateDTO.StateId);
            if (existingState == null) throw new NoSuchEntityException($"State with ID {stateDTO.StateId} not found.");
            _mapper.Map(stateDTO, existingState);
            var updatedState = await _stateRepository.Update(existingState);
            return _mapper.Map<StateDTO>(updatedState);
        }

        public async Task<bool> DeleteState(int id)
        {
            try
            {
                var state = await _stateRepository.Delete(id);
                if (state == null) throw new NoSuchEntityException($"State with ID {id} not found.");
                return true;
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException("Cannot delete state because it has associated cities. Please delete them first.");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<CityDTO> AddCity(AddCityDTO cityDTO)
        {
            try
            {
                var existingState = await _stateRepository.Get(cityDTO.StateId);
                if (existingState == null) throw new NoSuchEntityException($"State with ID {cityDTO.StateId} not found for this city.");

                var city = _mapper.Map<CityMaster>(cityDTO);
                city.Status = 1; // Set default status to Active
                var addedCity = await _cityRepository.Add(city);
                return _mapper.Map<CityDTO>(addedCity);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<CityDTO> UpdateCity(CityDTO cityDTO)
        {
            var existingCity = await _cityRepository.Get(cityDTO.CityId);
            if (existingCity == null) throw new NoSuchEntityException($"City with ID {cityDTO.CityId} not found.");
            _mapper.Map(cityDTO, existingCity);
            var updatedCity = await _cityRepository.Update(existingCity);
            return _mapper.Map<CityDTO>(updatedCity);
        }

        public async Task<bool> DeleteCity(int id)
        {
            try
            {
                var city = await _cityRepository.Delete(id);
                if (city == null) throw new NoSuchEntityException($"City with ID {id} not found.");
                return true;
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException("Cannot delete city because it has associated addresses. Please delete them first.");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}