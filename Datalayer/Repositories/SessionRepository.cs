using Datalayer.Repositories.Interfaces;
using Entities;

namespace Datalayer.Repositories
{
    public class SessionRepository : Repository<Session>, ISessionRepository
    {
        public SessionRepository(SportsystemContext context)
            : base(context)
        {
        }
        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }
    }
}
