using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models; 
using QuitQEcommerce.Models.DTOs.Common; 
using QuitQEcommerce.Services; 
using QuitQEcommerce.Exceptions; 
namespace QuitQEcommerce.Tests
{
    public class StatusServiceTests
    {
        private Mock<IStatusMasterRepository> _mockStatusMasterRepository;
        private Mock<IPeopleStatusMasterRepository> _mockPeopleStatusMasterRepository;
        private Mock<IProductStatusMasterRepository> _mockProductStatusMasterRepository;
        private Mock<IOrderStatusMasterRepository> _mockOrderStatusMasterRepository;
        private Mock<IMapper> _mockMapper;
        private StatusService _statusService;

        [SetUp]
        public void Setup()
        {
            _mockStatusMasterRepository = new Mock<IStatusMasterRepository>();
            _mockPeopleStatusMasterRepository = new Mock<IPeopleStatusMasterRepository>();
            _mockProductStatusMasterRepository = new Mock<IProductStatusMasterRepository>();
            _mockOrderStatusMasterRepository = new Mock<IOrderStatusMasterRepository>();
            _mockMapper = new Mock<IMapper>();

            _statusService = new StatusService(
                _mockStatusMasterRepository.Object,
                _mockPeopleStatusMasterRepository.Object,
                _mockProductStatusMasterRepository.Object,
                _mockOrderStatusMasterRepository.Object,
                _mockMapper.Object
            );
        }

        [Test]
        public async Task GetAllStatusMasters_ReturnsCollectionOfStatusDTOs_WhenStatusesExist()
        {
            // Arrange
            var statusesFromRepo = new List<StatusMaster>
            {
                new StatusMaster { StatusId = 1, StatusName = "Active" },
                new StatusMaster { StatusId = 2, StatusName = "Inactive" }
            };
            var mappedStatusDTOs = new List<StatusDTO>
            {
                new StatusDTO { StatusId = 1, StatusName = "Active" },
                new StatusDTO { StatusId = 2, StatusName = "Inactive" }
            };

            _mockStatusMasterRepository.Setup(repo => repo.GetAll())
                                       .ReturnsAsync(statusesFromRepo);
            _mockMapper.Setup(m => m.Map<ICollection<StatusDTO>>(statusesFromRepo))
                       .Returns(mappedStatusDTOs);

            // Act
            var result = await _statusService.GetAllStatusMasters();

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result, Has.Some.Property("StatusName").EqualTo("Active"));

            _mockStatusMasterRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<StatusDTO>>(statusesFromRepo), Times.Once);

        }

        [Test]
        public async Task GetAllStatusMasters_ThrowsNoEntriesInCollectionException_WhenNoStatusesFound()
        {
            // Arrange
            _mockStatusMasterRepository.Setup(repo => repo.GetAll())
                                       .ReturnsAsync(new List<StatusMaster>());

            // Act & Assert
            Assert.ThrowsAsync<NoEntriesInCollectionException>(async () => await _statusService.GetAllStatusMasters());

            _mockStatusMasterRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<StatusDTO>>(It.IsAny<List<StatusMaster>>()), Times.Never);
        }


        [TearDown]
        public void Teardown()
        {
            _mockStatusMasterRepository = null;
            _mockPeopleStatusMasterRepository = null;
            _mockProductStatusMasterRepository = null;
            _mockOrderStatusMasterRepository = null;
            _mockMapper = null;
            _statusService = null;
        }
    }
}