using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Repositories
{
    public class UserRepository : RepositoryDB<User, int>, IUserRepository
    {
        private readonly QuitQEcomContext _context;
        public UserRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<User?> Get(int key)
        {
            // Eager load related entities for user profile display
            return await _context.Users
                .Include(u => u.Address)
                    .ThenInclude(a => a.CityMaster)
                        .ThenInclude(cm => cm.StateMaster)
                            .ThenInclude(sm => sm.CountryMaster)
                .Include(u => u.PeopleStatusMaster)
                .FirstOrDefaultAsync(u => u.UserId == key);
        }

        // NEW: Method to get all users for the admin dashboard
        public async Task<ICollection<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }
    }
}