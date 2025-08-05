using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models.DTOs.Authentication;

namespace QuitQEcommerce.Interfaces
{
    public interface IAuthenticate
    {
        Task<LoginResponseDTO> Login(LoginRequestDTO loginRequest);
        Task<RegisterUserResponseDTO> RegisterUser(RegisterUserRequestDTO registerRequest);
        Task<RegisterSellerResponseDTO> RegisterSeller(RegisterSellerRequestDTO registerRequest);
    }
}
