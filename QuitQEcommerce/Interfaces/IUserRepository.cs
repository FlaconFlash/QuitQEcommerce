using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface IUserRepository : IRepositoryDB<User, int>
    {
        // Add any user-specific repository methods here if needed, beyond generic CRUD
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserByUsername(string username);
    }
}
