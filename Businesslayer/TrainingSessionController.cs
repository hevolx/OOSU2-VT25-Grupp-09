using Datalayer;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            return _unitOfWork.TrainingSessions.GetAllWithCoach();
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
