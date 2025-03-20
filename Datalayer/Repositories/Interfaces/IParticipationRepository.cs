using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IParticipationRepository : IRepository<Participation>
    {
        IEnumerable<Participation> GetParticipationsByTrainingSessionId(int trainingSessionId);
        IEnumerable<Participation> GetParticipationsByMemberId(int memberId);
        IEnumerable<Participation> GetParticipantByMemberIdAndTrainingSessionId(int memberId, int trainingSessionId);
        bool IsMemberAlreadyInSession(int memberId, int trainingSessionId);
        IEnumerable<Participation> GetPastParticipationsByMemberId(int memberId);
        void Update(Participation participation);
    }
}