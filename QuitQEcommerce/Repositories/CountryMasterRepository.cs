using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class CountryMasterRepository : RepositoryDB<CountryMaster, int>, ICountryMasterRepository
    {
        private readonly QuitQEcomContext _context;
        public CountryMasterRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<CountryMaster>> GetAll()
        {
            return await _context.CountryMasters
                .Include(cm => cm.StatusMaster)
                .ToListAsync();
        }

        public async Task<CountryMaster?> Get(int key)
        {
            return await _context.CountryMasters
                .Include(cm => cm.StatusMaster)
                .FirstOrDefaultAsync(cm => cm.CountryId == key);
        }
    }
}
