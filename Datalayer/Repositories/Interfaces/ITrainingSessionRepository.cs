using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface ITrainingSessionRepository : IRepository<TrainingSession>
    {
        IEnumerable<TrainingSession> GetAllTrainingSessions();
        IEnumerable<TrainingSession> GetTrainingSessionsByMemberId(int memberId);
        IEnumerable<TrainingSession> GetAvailableTrainingSessions(int maxParticipants);
        IEnumerable<TrainingSession> GetTrainingSessionDaily();
        IEnumerable<TrainingSession> GetTrainingSessionWeekly();
        IEnumerable<TrainingSession> GetTrainingSessionMonthly();
    }
}