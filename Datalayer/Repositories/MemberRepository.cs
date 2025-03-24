using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Entities.Model.Entities.Model;

namespace Datalayer.Repositories
{
    /// <summary>
    /// Repository class for managing Member entities.
    /// </summary>
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        /// <summary>
        /// Initierar en ny instans av <see cref="CoachRepository"/> klassen.
        /// </summary>
        /// <param name="context">Databaskontexten som ska användas av repositoriet.</param>
        public MemberRepository(SportsystemContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Hämtar <see cref="SportsystemContext"/> instansen.
        /// </summary>
        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }

        public void Update(Member member)
        {
            SportsystemContext.Members.Update(member);
        }


        public User AuthenticateMember(string username, string password)
        {
            return SportsystemContext.Members.FirstOrDefault(m => m.UserName == username && m.Password == password);
        }

        public IEnumerable<Member> GetActiveMembers()
        {
            return SportsystemContext.Members.Where(m => m.PaymentStatus).ToList();
        }

        public IEnumerable<Member> GetNonActiveMembers()
        {
            return SportsystemContext.Members.Where(m => !m.PaymentStatus).ToList();
        }
    }
}
