using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace QuitQEcommerce.Repositories
{
    public class AddressRepository : RepositoryDB<Address, int>, IAddressRepository
    {
        private readonly QuitQEcomContext _context;
        public AddressRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Address?> Get(int key)
        {
            return await _context.Addresses
                .Include(a => a.CityMaster)
                    .ThenInclude(cm => cm.StateMaster)
                        .ThenInclude(sm => sm.CountryMaster)
                .Include(a => a.StatusMaster)
                .FirstOrDefaultAsync(a => a.AddressId == key);
        }

        public async Task<ICollection<Address>> GetAll()
        {
            return await _context.Addresses
                .Include(a => a.CityMaster)
                    .ThenInclude(cm => cm.StateMaster)
                        .ThenInclude(sm => sm.CountryMaster)
                .Include(a => a.StatusMaster)
                .ToListAsync();
        }

        // The GetAddressesByUserId method has been removed from here
    }
}