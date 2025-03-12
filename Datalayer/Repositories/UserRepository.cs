using Datalayer.Repositories.Interfaces;
using Entities.Model.Entities.Model;

namespace Datalayer.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(SportsystemContext context)
            : base(context)
        {
        }
        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }
    }
}
