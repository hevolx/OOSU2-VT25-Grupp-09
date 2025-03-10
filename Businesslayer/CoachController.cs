using Datalayer;
using Entities.Model;

namespace Businesslayer
{
    public class CoachController
    {
        private readonly IUnitOfWork _unitOfWork;
        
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
