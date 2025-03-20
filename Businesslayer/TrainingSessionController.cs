using Datalayer;
using Entities.Model;

namespace Businesslayer
{
    public class TrainingSessionController
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainingSessionController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public IEnumerable<TrainingSession> GetAllTrainingSessions()
        {
            return _unitOfWork.TrainingSessions.GetAllTrainingSessions();
        }

        public IEnumerable<TrainingSession> GetTrainingSessionsByMemberId(int memberId)
        {
            return _unitOfWork.TrainingSessions.GetTrainingSessionsByMemberId(memberId);
        }

        public IEnumerable<TrainingSession> GetAvailableTrainingSessions(int maxParticipants)
        {
            return _unitOfWork.TrainingSessions.GetAvailableTrainingSessions(maxParticipants);
        }

        public IEnumerable<TrainingSession> GetTrainingSessionDaily()
        {
            return _unitOfWork.TrainingSessions.GetTrainingSessionDaily();
        }

        public IEnumerable<TrainingSession> GetTrainingSessionWeekly()
        {
            return _unitOfWork.TrainingSessions.GetTrainingSessionWeekly();
        }

        public IEnumerable<TrainingSession> GetTrainingSessionMonthly()
        {
            return _unitOfWork.TrainingSessions.GetTrainingSessionMonthly();
        }

        #region "CRUD"
        public void AddTrainingSessions(TrainingSession trainingSession)
        {
            _unitOfWork.TrainingSessions.Add(trainingSession);
            _unitOfWork.Save();
        }

        public void UpdateTrainingSession(TrainingSession trainingSession)
        {
            _unitOfWork.TrainingSessions.Get(trainingSession.TrainingSessionId);
            _unitOfWork.Save();
        }
        public void RemoveTrainingSession(TrainingSession trainingSession)
        {
            _unitOfWork.TrainingSessions.Remove(trainingSession);
            _unitOfWork.Save();
        }
        #endregion
    }
}
