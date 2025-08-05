using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class ProductStatusMasterRepository : RepositoryDB<ProductStatusMaster, int>, IProductStatusMasterRepository
    {
        private readonly QuitQEcomContext _context;
        public ProductStatusMasterRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<ProductStatusMaster>> GetAll()
        {
            return await _context.ProductStatusMasters.Include(prs => prs.StatusMaster).ToListAsync();
        }
    }
}
