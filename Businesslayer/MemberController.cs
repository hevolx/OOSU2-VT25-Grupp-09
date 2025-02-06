using Datalayer;
using Entities;

namespace Businesslayer
{
    public class MemberController
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberController()
        {
            _unitOfWork = new UnitOfWork();
        }
        public IEnumerable<Member> GetAllMembers()
        {
            return _unitOfWork.Members.GetAll();
        }
        public void AddMember(Member member) 
        {
            _unitOfWork.Members.Add(member);
            _unitOfWork.Save();
        }
    }
}
