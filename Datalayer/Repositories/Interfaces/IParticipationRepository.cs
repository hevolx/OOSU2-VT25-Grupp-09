using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IParticipationRepository : IRepository<Participation>
    {
        IEnumerable<Participation> GetParticipationsByTrainingSessionId(int trainingSessionId);
        bool IsMemberAlreadyInSession(int memberId, int trainingSessionId);
    }
}