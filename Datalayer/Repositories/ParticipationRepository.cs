using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;

namespace Datalayer.Repositories
{
    public class ParticipationRepository : Repository<Participation>, IParticipationRepository
    {
        public ParticipationRepository(SportsystemContext context)
            : base(context)
        {
        }

        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }

        public IEnumerable<Participation> GetParticipationsByTrainingSessionId(int trainingSessionId)
        {
            return SportsystemContext.Participations
                .Where(p => p.TrainingSessionId == trainingSessionId)
                .Include(p => p.Member) // Inkluderar Member data
                .Include(p => p.TrainingSession) // Inkluderar TrainingSession data
                .ToList();
        }
        public IEnumerable<Participation> GetParticipationsByMemberId(int memberId)
        {
            return SportsystemContext.Participations
                .Where(p => p.MemberId == memberId)
                .Include(p => p.Member) // Inkluderar Member data
                .Include(p => p.TrainingSession) // Inkluderar TrainingSession data
                .ToList();
        }

        public IEnumerable<Participation> GetParticipantByMemberIdAndTrainingSessionId(int memberId, int trainingSessionId)
        {
            return SportsystemContext.Participations
                .Where(p => p.MemberId == memberId && p.TrainingSessionId == trainingSessionId)
                .Include(p => p.Member) // Inkluderar Member data
                .Include(p => p.TrainingSession) // Inkluderar TrainingSession data
                .ToList();
        }

        public bool IsMemberAlreadyInSession(int memberId, int trainingSessionId)
        {
            return SportsystemContext.Participations
                .Any(p => p.MemberId == memberId && p.TrainingSessionId == trainingSessionId);
        }
    }
}
