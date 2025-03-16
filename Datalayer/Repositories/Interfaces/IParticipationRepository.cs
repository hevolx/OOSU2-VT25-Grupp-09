using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IParticipationRepository : IRepository<Participation>
    {
        IEnumerable<Participation> GetParticipationsByTrainingSessionId(int trainingSessionId);
        IEnumerable<Participation> GetParticipationsByMemberId(int memberId);
        bool IsMemberAlreadyInSession(int memberId, int trainingSessionId);
    }
}