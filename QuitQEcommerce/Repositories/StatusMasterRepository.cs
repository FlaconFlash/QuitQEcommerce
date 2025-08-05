using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Repositories
{
    public class StatusMasterRepository : RepositoryDB<StatusMaster, int>, IStatusMasterRepository
    {
        public StatusMasterRepository(QuitQEcomContext context) : base(context)
        {
        }
    }
}
