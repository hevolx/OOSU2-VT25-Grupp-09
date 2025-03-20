using Businesslayer.Services;
using Datalayer;
using Entities.Model;

namespace Businesslayer
{
    public class CoachController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApiService _apiService;

        public CoachController()
        {
            _unitOfWork = new UnitOfWork();
            _apiService = new ApiService();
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

        public async Task<Coach> AddRandomCoachFromApiAsync()
        {
            var (coach, _) = await _apiService.GetCoachAndMemberAsync();
            _unitOfWork.Coaches.Add(coach);
            _unitOfWork.Save();
            return coach;
        }
        public async Task<Member> AddRandomMemberFromApiAsync()
        {
            var (_, member) = await _apiService.GetCoachAndMemberAsync();
            _unitOfWork.Members.Add(member);
            _unitOfWork.Save();
            return member;
        }
    }
}
