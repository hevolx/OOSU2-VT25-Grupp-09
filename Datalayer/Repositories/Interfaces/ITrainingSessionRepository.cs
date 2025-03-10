using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface ITrainingSessionRepository : IRepository<TrainingSession>
    {
        IEnumerable<TrainingSession> GetAllWithCoach();
    }
}