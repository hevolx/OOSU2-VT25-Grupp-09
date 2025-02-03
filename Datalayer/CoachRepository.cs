using Entities;

namespace Datalayer
{
    public class CoachRepository : Repository<Coach>, ICoachRepository
    {
        public CoachRepository(SportsystemContext context) 
            : base(context) 
        { 
        }
        public SportsystemContext SportsystemContext
        {
            get { return _context as SportsystemContext; }
        }
    }//k
}
