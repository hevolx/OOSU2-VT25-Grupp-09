using Datalayer;
using Entities.Model;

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
            return _unitOfWork.Participations.GetParticipationsByTrainingSessionId(trainingSessionId);
        }
        public IEnumerable<Participation> GetParticipationsByMemberId(int memberId)
        {
            return _unitOfWork.Participations.GetParticipationsByMemberId(memberId);
        }

        public IEnumerable<Participation> GetParticipantByMemberIdAndTrainingSessionId(int memberId, int trainingSessionId)
        {
            return _unitOfWork.Participations.GetParticipantByMemberIdAndTrainingSessionId(memberId, trainingSessionId);
        }
        public bool IsMemberAlreadyInSession(int memberId, int trainingSessionId)
        {
            return _unitOfWork.Participations.IsMemberAlreadyInSession(memberId, trainingSessionId);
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
        public IEnumerable<Participation> GetPastParticipationsByMemberId(int memberId)
        {
            return _unitOfWork.Participations.GetPastParticipationsByMemberId(memberId);
        }
    }
}
