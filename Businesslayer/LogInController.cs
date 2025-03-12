using Datalayer;
using Entities.Model; // Add this using directive
using Entities.Model.Entities.Model;

namespace Businesslayer
{
    /// <summary>
    /// Controller for handling login operations.
    /// </summary>
    public class LogInController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogInController"/> class.
        /// </summary>
        public LogInController()
        {
            _unitOfWork = new UnitOfWork();
        }

        /// <summary>
        /// Authenticates a user by comparing the provided username and password.
        /// </summary>
        /// <param name="username">The username entered by the user.</param>
        /// <param name="password">The password entered by the user.</param>
        /// <returns>Returns a <see cref="User"/> object if authentication is successful; otherwise, null.</returns>
        public User AuthenticateUser(string username, string password)
        {

            Coach coach = _unitOfWork.Coaches.GetAll()
                .FirstOrDefault(c => c.UserName == username && c.Password == password);

            if (coach != null)
            {
                return coach;
            }
            else
            {
                Member member = _unitOfWork.Members.GetAll()
               .FirstOrDefault(m => m.UserName == username && m.Password == password);
                return member;
            }

        }
    }
}