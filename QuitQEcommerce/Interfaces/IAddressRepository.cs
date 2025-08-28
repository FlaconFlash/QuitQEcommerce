using QuitQEcommerce.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IAddressRepository : IRepositoryDB<Address, int>
    {
        // Removed the GetAddressesByUserId method signature
    }
}