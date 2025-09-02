using NUnit.Framework;
using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Region;
using QuitQEcommerce.Services;
using QuitQEcommerce.Exceptions;
using log4net;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace QuitQEcommerce.Tests
{
    public class AddressServiceTests
    {
        private Mock<IAddressRepository> _mockAddressRepository;
        private Mock<ICountryMasterRepository> _mockCountryMasterRepository;
        private Mock<IStateMasterRepository> _mockStateMasterRepository;
        private Mock<ICityMasterRepository> _mockCityMasterRepository;
        private Mock<IUserRepository> _mockUserRepository;
        private Mock<IMapper> _mockMapper;
        private AddressService _addressService;
        private ILog _logger;

        [SetUp]
        public void Setup()
        {
            _mockAddressRepository = new Mock<IAddressRepository>();
            _mockCountryMasterRepository = new Mock<ICountryMasterRepository>();
            _mockStateMasterRepository = new Mock<IStateMasterRepository>();
            _mockCityMasterRepository = new Mock<ICityMasterRepository>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _logger = LogManager.GetLogger(typeof(AddressServiceTests));

            _addressService = new AddressService(
                _mockAddressRepository.Object,
                _mockCityMasterRepository.Object,
                _mockStateMasterRepository.Object,
                _mockCountryMasterRepository.Object,
                _mockUserRepository.Object,
                _mockMapper.Object
            );
        }

        [Test]
        public async Task GetAllCountries_ReturnsCollectionOfCountryDTOs_WhenCountriesExist()
        {
            // Arrange
            var countriesFromRepo = new List<CountryMaster>
            {
                new CountryMaster { CountryId = 1, CountryName = "India", Status = 1 },
                new CountryMaster { CountryId = 2, CountryName = "USA", Status = 1 }
            };

            var mappedCountryDTOs = new List<CountryDTO>
            {
                new CountryDTO { CountryId = 1, CountryName = "India" },
                new CountryDTO { CountryId = 2, CountryName = "USA" }
            };

            _mockCountryMasterRepository.Setup(repo => repo.GetAll())
                                        .ReturnsAsync(countriesFromRepo);

            _mockMapper.Setup(m => m.Map<ICollection<CountryDTO>>(It.IsAny<ICollection<CountryMaster>>()))
                       .Returns(mappedCountryDTOs);

            // Act
            var result = await _addressService.GetAllCountries();

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result, Has.Some.Property("CountryName").EqualTo("India"));

            _mockCountryMasterRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<CountryDTO>>(countriesFromRepo), Times.Once);
        }

        [Test]
        public async Task GetAllCountries_ReturnsNull_WhenMapperReturnsNull()
        {
            // Arrange
            var countriesFromRepo = new List<CountryMaster>
            {
                new CountryMaster { CountryId = 1, CountryName = "India", Status = 1 },
                new CountryMaster { CountryId = 2, CountryName = "USA", Status = 1 }
            };

            _mockCountryMasterRepository.Setup(repo => repo.GetAll())
                                        .ReturnsAsync(countriesFromRepo);

            _mockMapper.Setup(m => m.Map<ICollection<CountryDTO>>(It.IsAny<ICollection<CountryMaster>>()))
                       .Returns((ICollection<CountryDTO>)null);

            // Act
            var result = await _addressService.GetAllCountries();

            // Assert
            Assert.IsNull(result);

            _mockCountryMasterRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<CountryDTO>>(countriesFromRepo), Times.Once);
        }

        [Test]
        public async Task GetAllCountries_ThrowsNoEntriesInCollectionException_WhenNoCountriesFound()
        {
            // Arrange
            _mockCountryMasterRepository.Setup(repo => repo.GetAll())
                                        .ReturnsAsync(new List<CountryMaster>());

            // Act & Assert
            Assert.ThrowsAsync<NoEntriesInCollectionException>(async () => await _addressService.GetAllCountries());

            _mockCountryMasterRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<CountryDTO>>(It.IsAny<List<CountryMaster>>()), Times.Never);
        }

        [TearDown]
        public void Teardown()
        {
            _mockAddressRepository = null;
            _mockCountryMasterRepository = null;
            _mockStateMasterRepository = null;
            _mockCityMasterRepository = null;
            _mockUserRepository = null;
            _mockMapper = null;
            _addressService = null;
        }
    }
}
