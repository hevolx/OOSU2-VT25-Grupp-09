using Entities.Model;
using Entities.Model.Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface ICoachRepository : IRepository<Coach>
    {
        public User AuthenticateCoach(string username, string password);

    }
}
