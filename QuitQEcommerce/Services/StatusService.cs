using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Common;

namespace QuitQEcommerce.Services
{
    public class StatusService : IStatusService
    {
        private readonly IStatusMasterRepository _statusMasterRepository;
        private readonly IPeopleStatusMasterRepository _peopleStatusMasterRepository;
        private readonly IProductStatusMasterRepository _productStatusMasterRepository;
        private readonly IOrderStatusMasterRepository _orderStatusMasterRepository;
        private readonly IMapper _mapper;

        public StatusService(IStatusMasterRepository statusMasterRepository,
                             IPeopleStatusMasterRepository peopleStatusMasterRepository,
                             IProductStatusMasterRepository productStatusMasterRepository,
                             IOrderStatusMasterRepository orderStatusMasterRepository,
                             IMapper mapper)
        {
            _statusMasterRepository = statusMasterRepository;
            _peopleStatusMasterRepository = peopleStatusMasterRepository;
            _productStatusMasterRepository = productStatusMasterRepository;
            _orderStatusMasterRepository = orderStatusMasterRepository;
            _mapper = mapper;
        }

        public async Task<ICollection<StatusDTO>> GetAllOrderStatusMasters()
        {
            var statuses = await _orderStatusMasterRepository.GetAll();
            if (statuses == null || !statuses.Any())
            {
                throw new NoEntriesInCollectionException("No order statuses found.");
            }
            return _mapper.Map<ICollection<StatusDTO>>(statuses);
        }

        public async Task<ICollection<StatusDTO>> GetAllPeopleStatusMasters()
        {
            var statuses = await _peopleStatusMasterRepository.GetAll();
            if (statuses == null || !statuses.Any())
            {
                throw new NoEntriesInCollectionException("No people statuses found.");
            }
            return _mapper.Map<ICollection<StatusDTO>>(statuses);
        }

        public async Task<ICollection<StatusDTO>> GetAllProductStatusMasters()
        {
            var statuses = await _productStatusMasterRepository.GetAll();
            if (statuses == null || !statuses.Any())
            {
                throw new NoEntriesInCollectionException("No product statuses found.");
            }
            return _mapper.Map<ICollection<StatusDTO>>(statuses);
        }

        public async Task<ICollection<StatusDTO>> GetAllStatusMasters()
        {
            var statuses = await _statusMasterRepository.GetAll();
            if (statuses == null || !statuses.Any())
            {
                throw new NoEntriesInCollectionException("No general statuses found.");
            }
            return _mapper.Map<ICollection<StatusDTO>>(statuses);
        }
    }
}
