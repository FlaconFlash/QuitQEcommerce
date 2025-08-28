using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Repositories
{
    public class SellerRepository : RepositoryDB<Seller, int>, ISellerRepository
    {
        private readonly QuitQEcomContext _context;
        public SellerRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Seller?> GetSellerByEmail(string email)
        {
            return await _context.Sellers.FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task<Seller?> GetSellerByName(string name)
        {
            return await _context.Sellers.FirstOrDefaultAsync(s => s.SellerName == name);
        }

        public async Task<Seller?> Get(int key)
        {
            return await _context.Sellers
                .Include(s => s.Address)
                    .ThenInclude(a => a.CityMaster)
                        .ThenInclude(cm => cm.StateMaster)
                            .ThenInclude(sm => sm.CountryMaster)
                .Include(s => s.PeopleStatusMaster)
                .FirstOrDefaultAsync(s => s.SellerId == key);
        }

        // NEW: Method to get all sellers
        public async Task<ICollection<Seller>> GetAllSellers()
        {
            return await _context.Sellers.ToListAsync();
        }
    }
}