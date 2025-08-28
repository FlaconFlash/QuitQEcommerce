using QuitQEcommerce.Models.DTOs.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDTO> GetUserProfile(int userId);
        Task<UserProfileDTO> UpdateUserProfile(UpdateUserDTO userDTO);
        Task<bool> DeleteUser(int userId);
        Task<ICollection<UserProfileDTO>> GetAllUsers(); // NEW: get all users
    }
}