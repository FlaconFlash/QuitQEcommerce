using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Repositories
{
    public class AuthUserRepository : RepositoryDB<AuthUser, string>, IAuthUserRepository
    {
        private readonly QuitQEcomContext _context;
        public AuthUserRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        // Specific methods can be added here if needed, but generic methods from base are usually sufficient for AuthUser.
    }
}
