using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Repositories
{
    public class CityMasterRepository : RepositoryDB<CityMaster, int>, ICityMasterRepository
    {
         private readonly QuitQEcomContext _context;
    public CityMasterRepository(QuitQEcomContext context) : base(context)
    {
        _context = context;
    }

    public async Task<ICollection<CityMaster>> GetAll()
    {
        return await _context.CityMasters
            .Include(cm => cm.StateMaster)
                .ThenInclude(sm => sm.CountryMaster)
            .Include(cm => cm.StatusMaster)
            .ToListAsync();
    }

    public async Task<CityMaster?> Get(int key)
    {
        return await _context.CityMasters
            .Include(cm => cm.StateMaster)
                .ThenInclude(sm => sm.CountryMaster)
            .Include(cm => cm.StatusMaster)
            .FirstOrDefaultAsync(cm => cm.CityId == key);
    }
}
}
