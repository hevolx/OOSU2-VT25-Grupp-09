using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Entities.Model.Entities.Model;

namespace Datalayer.Repositories
{
    public class CoachRepository : Repository<Coach>, ICoachRepository
    {
        public CoachRepository(SportsystemContext context)
            : base(context)
        {
        }

        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }

        public User AuthenticateCoach(string username, string password)
        {
            return SportsystemContext.Coaches.FirstOrDefault(c => c.UserName == username && c.Password == password);
        }
    }
}
