using Datalayer.Repositories.Interfaces;
using Entities;

namespace Datalayer.Repositories
{
    public class TrainingSessionRepository : Repository<TrainingSession>, ITrainingSessionRepository
    {
        public TrainingSessionRepository(SportsystemContext context)
            : base(context)
        {
        }

        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }
    }
}
