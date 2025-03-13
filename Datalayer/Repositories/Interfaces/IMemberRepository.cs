using Entities.Model;
using Entities.Model.Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IMemberRepository : IRepository<Member>
    {
        public User AuthenticateMember(string username, string password);
        public IEnumerable<Member> GetActiveMembers();

    }
}