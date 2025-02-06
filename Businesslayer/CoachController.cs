using Datalayer;
using Entities;

namespace Businesslayer
{
    public class CoachController
    {
        private readonly IUnitOfWork _unitOfWork;

        // Constructor to accept UnitOfWork via dependency injection
        public CoachController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public IEnumerable<Coach> GetAllCoaches()
        {
            return _unitOfWork.Coaches.GetAll();
        }

        public void AddCoach(Coach coach)
        {
            _unitOfWork.Coaches.Add(coach);
            _unitOfWork.Save();
        }
    }
}
