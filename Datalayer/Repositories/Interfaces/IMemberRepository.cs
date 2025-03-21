using Entities.Model;
using Entities.Model.Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IMemberRepository : IRepository<Member>
    {
        public void Update(Member member);
        public User AuthenticateMember(string username, string password);
        public IEnumerable<Member> GetActiveMembers();
        public IEnumerable<Member> GetNonActiveMembers();
    }
}