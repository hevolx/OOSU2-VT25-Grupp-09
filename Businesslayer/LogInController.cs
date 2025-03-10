using Datalayer;
using Entities.Model;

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
            var coach = _unitOfWork.Coaches.GetAll()
                .FirstOrDefault(c => c.UserName == username && c.Password == password);

            if (coach != null) return coach;

            var member = _unitOfWork.Members.GetAll()
               .FirstOrDefault(m => m.UserName == username && m.Password == password);

            return member;
        }
    }
}
