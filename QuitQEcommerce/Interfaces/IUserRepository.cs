using QuitQEcommerce.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IUserRepository : IRepositoryDB<User, int>
    {
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserByUsername(string username);
        Task<ICollection<User>> GetAllUsers(); // NEW: method to get all users
    }
}