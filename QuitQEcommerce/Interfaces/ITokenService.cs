using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Auth;

namespace QuitQEcommerce.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(TokenUser user);
        string GenerateToken(User userForToken);
    }
}