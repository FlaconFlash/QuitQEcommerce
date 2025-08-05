using QuitQEcommerce.Models.DTOs.User;

namespace QuitQEcommerce.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDTO> GetUserProfile(int userId);
        Task<UserProfileDTO> UpdateUserProfile(UpdateUserDTO userDTO);
        Task<bool> DeleteUser(int userId);
        // Additional methods as needed, e.g., changing password (via Auth service), viewing orders
    }
}
