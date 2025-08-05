using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class PeopleStatusMasterRepository : RepositoryDB<PeopleStatusMaster, int>, IPeopleStatusMasterRepository
    {
        private readonly QuitQEcomContext _context;
        public PeopleStatusMasterRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<PeopleStatusMaster>> GetAll()
        {
            return await _context.PeopleStatusMasters.Include(ps => ps.StatusMaster).ToListAsync();
        }
    }
}
