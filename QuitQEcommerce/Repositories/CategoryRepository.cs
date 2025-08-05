using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class CategoryRepository : RepositoryDB<CategoryMaster, int>, ICategoryRepository
    {
        private readonly QuitQEcomContext _context;
        public CategoryRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<CategoryMaster>> GetAll()
        {
            return await _context.CategoryMasters.Include(c => c.StatusMaster).ToListAsync();
        }

        public async Task<CategoryMaster?> Get(int key)
        {
            return await _context.CategoryMasters.Include(c => c.StatusMaster).FirstOrDefaultAsync(c => c.CategoryId == key);
        }
    }
}
