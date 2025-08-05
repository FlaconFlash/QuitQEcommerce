using QuitQEcommerce.Models.DTOs.Common;

namespace QuitQEcommerce.Interfaces
{
    public interface IStatusService
    {
        Task<ICollection<StatusDTO>> GetAllStatusMasters();
        Task<ICollection<StatusDTO>> GetAllPeopleStatusMasters();
        Task<ICollection<StatusDTO>> GetAllProductStatusMasters();
        Task<ICollection<StatusDTO>> GetAllOrderStatusMasters();
    }
}
