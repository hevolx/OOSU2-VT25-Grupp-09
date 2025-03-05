using Datalayer;
using Entities;

namespace Businesslayer
{
    public class LogInController
    {
        private readonly IUnitOfWork _unitOfWork;

        //Konstruktor som initierar UnitOfWork för att hantera databasoperationer
        public LogInController()
        {
            _unitOfWork = new UnitOfWork();
        }
        /// <summary>
        /// Metod som autentiserar användare genom att jämföra användarnamn och lösenord.
        /// Tar in parametrar för användarnamn och lösenord som skrivs in av användaren
        /// och retunerar antingen coach eller member.
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public User AuthenticateUser(string username, string password)
        {
            Coach coach = (Coach)_unitOfWork.Coaches.AuthenticateCoach(username, password);

            if (coach != null) return coach;

            Member member = (Member)_unitOfWork.Members.AuthenticateMember(username, password);

            return member;
        }
    }
}
