using Datalayer.Repositories.Interfaces;
using Entities;

namespace Datalayer.Repositories
{
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        public MemberRepository(SportsystemContext context)
            : base(context)
        {
        }
        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }
    }
}
