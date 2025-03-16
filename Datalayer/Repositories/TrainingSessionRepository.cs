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

        public IEnumerable<TrainingSession> GetAllTrainingSessions()
        {
            return SportsystemContext.TrainingSessions
                .Include(ts => ts.Coach)
                .Include(ts => ts.Participations)
                .ToList();
        }

        public IEnumerable<TrainingSession> GetTrainingSessionsByMemberId(int memberId)
        {
            return SportsystemContext.TrainingSessions
                .Include(ts => ts.Coach)
                .Include(ts => ts.Participations)
                .Where(ts => ts.Participations.Any(p => p.MemberId == memberId))
                .ToList();
        }

        public IEnumerable<TrainingSession> GetAvailableTrainingSessions(int maxParticipants)
        {
            return SportsystemContext.TrainingSessions
                .Include(ts => ts.Coach)
                .Include(ts => ts.Participations)
                .Where(ts => ts.Participations.Count < maxParticipants)
                .ToList();
        }
    }
}
