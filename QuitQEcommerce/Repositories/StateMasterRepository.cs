using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class StateMasterRepository : RepositoryDB<StateMaster, int>, IStateMasterRepository
    {
        private readonly QuitQEcomContext _context;
        public StateMasterRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<StateMaster>> GetAll()
        {
            return await _context.StateMasters
                .Include(sm => sm.CountryMaster)
                .Include(sm => sm.StatusMaster)
                .ToListAsync();
        }

        public async Task<StateMaster?> Get(int key)
        {
            return await _context.StateMasters
                .Include(sm => sm.CountryMaster)
                .Include(sm => sm.StatusMaster)
                .FirstOrDefaultAsync(sm => sm.StateId == key);
        }
    }
}
