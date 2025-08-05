// QuitQEcommerce.Interfaces/IAuthService.cs
using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> Register<T>(T registerDTO, string role) where T : class;
        Task<LoginResponseDTO> Login(LoginRequestDTO loginDTO); // Changed here
    }
}