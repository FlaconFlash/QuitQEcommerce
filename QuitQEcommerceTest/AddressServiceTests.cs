using NUnit.Framework;
using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models; 
using QuitQEcommerce.Models.DTOs.Address; 
using QuitQEcommerce.Models.DTOs.Common; 
using QuitQEcommerce.Services; 
using QuitQEcommerce.Exceptions; 


namespace QuitQEcommerce.Tests
{
    public class AddressServiceTests
    {
        private Mock<IAddressRepository> _mockAddressRepository;
        private Mock<ICountryMasterRepository> _mockCountryMasterRepository;
        private Mock<IStateMasterRepository> _mockStateMasterRepository;
        private Mock<ICityMasterRepository> _mockCityMasterRepository;
        private Mock<IMapper> _mockMapper;
        private AddressService _addressService;

        [SetUp]
        public void Setup()
        {
            _mockAddressRepository = new Mock<IAddressRepository>();
            _mockCountryMasterRepository = new Mock<ICountryMasterRepository>();
            _mockStateMasterRepository = new Mock<IStateMasterRepository>();
            _mockCityMasterRepository = new Mock<ICityMasterRepository>();
            _mockMapper = new Mock<IMapper>();
           

            _addressService = new AddressService(
                _mockAddressRepository.Object,
                _mockCityMasterRepository.Object,   
                _mockStateMasterRepository.Object,  
                _mockCountryMasterRepository.Object,
                _mockMapper.Object                  
                                                   
            );
        }

        [Test]
        public async Task AddAddress_ReturnsAddressDTO_OnSuccess()
        {
         
            var addAddressDTO = new AddAddressDTO { StreetName = "123 Main St", CityId = 1, Zipcode = "12345" };
            var cityMaster = new CityMaster { CityId = 1, CityName = "Test City", StateMaster = new StateMaster { StateId = 1, StateName = "Test State", CountryMaster = new CountryMaster { CountryId = 1, CountryName = "Test Country" } } };
            var addressEntity = new Address { AddressId = 1, StreetName = "123 Main St", CityId = 1, BuildingName = "Building A", DoorNumber = "101", Zipcode = "12345", Status = 1 };
            var addressDTO = new AddressDTO { AddressId = 1, StreetName = "123 Main St", CityName = "Test City", StateName = "Test State", CountryName = "Test Country", Zipcode = "12345", StatusName = "Active" };

            _mockCityMasterRepository.Setup(repo => repo.Get(addAddressDTO.CityId))
                                     .ReturnsAsync(cityMaster);
            _mockMapper.Setup(m => m.Map<Address>(addAddressDTO))
                       .Returns(addressEntity);
            _mockAddressRepository.Setup(repo => repo.Add(It.IsAny<Address>()))
                                  .ReturnsAsync(addressEntity);
            _mockAddressRepository.Setup(repo => repo.Get(addressEntity.AddressId))
                                  .ReturnsAsync(addressEntity);
            _mockMapper.Setup(m => m.Map<AddressDTO>(addressEntity))
                       .Returns(addressDTO);

          
            var result = await _addressService.AddAddress(addAddressDTO);

      
            Assert.IsNotNull(result);
            Assert.AreEqual(addressDTO.AddressId, result.AddressId);
            Assert.AreEqual(addressDTO.StreetName, result.StreetName);
            Assert.AreEqual(addressDTO.CityName, result.CityName);

            _mockCityMasterRepository.Verify(repo => repo.Get(addAddressDTO.CityId), Times.Once);
            _mockMapper.Verify(m => m.Map<Address>(addAddressDTO), Times.Once);
            _mockAddressRepository.Verify(repo => repo.Add(It.IsAny<Address>()), Times.Once);
            _mockAddressRepository.Verify(repo => repo.Get(addressEntity.AddressId), Times.Once);
            _mockMapper.Verify(m => m.Map<AddressDTO>(addressEntity), Times.Once);
        }

        [Test]
        public async Task GetAllCountries_ReturnsCollectionOfStatusDTOs_WhenCountriesExist()
        {
   
            var countriesFromRepo = new List<CountryMaster>
            {
                new CountryMaster { CountryId = 1, CountryName = "India", Status = 1 },
                new CountryMaster { CountryId = 2, CountryName = "USA", Status = 1 }
            };
            var mappedStatusDTOs = new List<StatusDTO>
            {
                new StatusDTO { StatusId = 1, StatusName = "India" },
                new StatusDTO { StatusId = 2, StatusName = "USA" }
            };

            _mockCountryMasterRepository.Setup(repo => repo.GetAll())
                                        .ReturnsAsync(countriesFromRepo);
            _mockMapper.Setup(m => m.Map<ICollection<StatusDTO>>(countriesFromRepo))
                       .Returns(mappedStatusDTOs);


            var result = await _addressService.GetAllCountries();


            Assert.IsNotNull(result);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result, Has.Some.Property("StatusName").EqualTo("India"));

            _mockCountryMasterRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<StatusDTO>>(countriesFromRepo), Times.Once);
        }

        [Test]
        public async Task GetAllCountries_ThrowsNoEntriesInCollectionException_WhenNoCountriesFound()
        {

            _mockCountryMasterRepository.Setup(repo => repo.GetAll())
                                        .ReturnsAsync(new List<CountryMaster>());


            Assert.ThrowsAsync<NoEntriesInCollectionException>(async () => await _addressService.GetAllCountries());

            _mockCountryMasterRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<StatusDTO>>(It.IsAny<List<CountryMaster>>()), Times.Never);
        }

        [TearDown]
        public void Teardown()
        {
            _mockAddressRepository = null;
            _mockCountryMasterRepository = null;
            _mockStateMasterRepository = null;
            _mockCityMasterRepository = null;
            _mockMapper = null;
            _addressService = null;
        }
    }
} 