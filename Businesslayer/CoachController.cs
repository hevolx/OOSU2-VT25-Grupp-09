using Datalayer;
using Entities;

namespace Businesslayer
{
    public class CoachController
    {
        private readonly UnitOfWork _unitOfWork;

        // Constructor to accept UnitOfWork via dependency injection
        public CoachController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
