// QuitQEcommerce/Repositories/OrderRepository.cs
using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace QuitQEcommerce.Repositories
{
    public class OrderRepository : RepositoryDB<Order, int>, IOrderRepository
    {
        private readonly QuitQEcomContext _context;
        public OrderRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<Order>> GetOrdersByUserId(int userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderStatusMaster)
                .Include(o => o.ShippingAddress)
                    .ThenInclude(a => a.CityMaster)
                        .ThenInclude(cm => cm.StateMaster)
                            .ThenInclude(sm => sm.CountryMaster)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithDetails(int orderId)
        {
            return await _context.Orders
                .Where(o => o.OrderId == orderId)
                .Include(o => o.OrderStatusMaster)
                .Include(o => o.User)
                .Include(o => o.ShippingAddress)
                    .ThenInclude(a => a.CityMaster)
                        .ThenInclude(cm => cm.StateMaster)
                            .ThenInclude(sm => sm.CountryMaster)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync();
        }

        // NEW: Method to get all orders for a specific seller
        public async Task<ICollection<Order>> GetOrdersBySellerId(int sellerId)
        {
            return await _context.Orders
                .Include(o => o.OrderStatusMaster)
                .Include(o => o.ShippingAddress)
                    .ThenInclude(a => a.CityMaster)
                        .ThenInclude(cm => cm.StateMaster)
                            .ThenInclude(sm => sm.CountryMaster)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Where(o => o.OrderDetails.Any(od => od.Product.SellerId == sellerId))
                .ToListAsync();
        }
    }
}