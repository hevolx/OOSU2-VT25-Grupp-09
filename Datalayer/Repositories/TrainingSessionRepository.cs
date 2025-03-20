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

        public IEnumerable<TrainingSession> GetTrainingSessionDaily()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            return SportsystemContext.TrainingSessions
                .Include(ts => ts.Coach)
                .Include(ts => ts.Participations)
                .Where(ts => ts.StartDate == today)
                .ToList();
        }

        public IEnumerable<TrainingSession> GetTrainingSessionWeekly()
        {
            var startOfWeek = DateOnly.FromDateTime(DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek));
            var endOfWeek = startOfWeek.AddDays(7);
            return SportsystemContext.TrainingSessions
                .Include(ts => ts.Coach)
                .Include(ts => ts.Participations)
                .Where(ts => ts.StartDate >= startOfWeek && ts.StartDate < endOfWeek)
                .ToList();
        }

        public IEnumerable<TrainingSession> GetTrainingSessionMonthly()
        {
            var startOfMonth = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1);
            return SportsystemContext.TrainingSessions
                .Include(ts => ts.Coach)
                .Include(ts => ts.Participations)
                .Where(ts => ts.StartDate >= startOfMonth && ts.StartDate < endOfMonth)
                .ToList();
        }
    }
}
