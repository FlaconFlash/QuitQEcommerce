// QuitQEcommerce.Interfaces/ITokenService.cs
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Auth; // Ensure this using directive is present

namespace QuitQEcommerce.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(TokenUser user);
        string GenerateToken(User userForToken);
    }
}