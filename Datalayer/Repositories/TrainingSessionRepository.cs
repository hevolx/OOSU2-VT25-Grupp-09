using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;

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

        public IEnumerable<TrainingSession> GetAllWithCoach()
        {
            return SportsystemContext.TrainingSessions
                .Include(ts => ts.Coach) // Inkluderar Coach
                .ToList();
        }
    }
}
