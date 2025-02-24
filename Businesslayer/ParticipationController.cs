using Datalayer;
using Entities;

namespace Businesslayer
{
    public class ParticipationController
    {
        private readonly IUnitOfWork _unitOfWork;

        public ParticipationController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public IEnumerable<Participation> GetAllParticipations()
        {
            return _unitOfWork.Participations.GetAll();
        }
        public IEnumerable<Participation> GetParticipationsByTrainingSessionId(int trainingSessionId)
        {
            return _unitOfWork.Participations.Find(p => p.TrainingSessionId == trainingSessionId);
        }

        public void AddParticipation(Participation participation)
        {
            _unitOfWork.Participations.Add(participation);
            _unitOfWork.Save();
        }
        public void RemoveParticipation(Participation participation)
        {
            _unitOfWork.Participations.Remove(participation);
            _unitOfWork.Save();
        }
    }
}
