using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class OrderDetailsRepository : RepositoryDB<OrderDetails, int>, IOrderDetailsRepository
    {
        private readonly QuitQEcomContext _context;
        public OrderDetailsRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<OrderDetails>> GetOrderDetailsByOrderId(int orderId)
        {
            return await _context.OrderDetails
                .Where(od => od.OrderId == orderId)
                .Include(od => od.Product)
                .ToListAsync();
        }

        public async Task<OrderDetails?> Get(int key)
        {
            return await _context.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                .FirstOrDefaultAsync(od => od.Sino == key);
        }
    }
}
