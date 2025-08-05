using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class OrderStatusMasterRepository : RepositoryDB<OrderStatusMaster, int>, IOrderStatusMasterRepository
    {
        private readonly QuitQEcomContext _context;
        public OrderStatusMasterRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<OrderStatusMaster>> GetAll()
        {
            return await _context.OrderStatusMasters.Include(os => os.StatusMaster).ToListAsync();
        }
    }
}
