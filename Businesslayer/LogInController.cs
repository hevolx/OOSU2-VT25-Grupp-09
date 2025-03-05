using Datalayer;
using Entities;

namespace Businesslayer
{
    public class LogInController
    {
        private readonly IUnitOfWork _unitOfWork;

        public LogInController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public User AuthenticateUser(string username, string password)
        {
            Coach coach = (Coach)_unitOfWork.Coaches.AuthenticateCoach(username, password);

            if (coach != null) return coach;

            Member member = (Member)_unitOfWork.Members.AuthenticateMember(username, password);

            return member;
        }
    }
}
