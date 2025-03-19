using Businesslayer.Services;
using Datalayer;
using Entities.Model;

namespace Businesslayer
{
    public class MemberController
    {
        // En instans av IUnitOfWork skapas för att nå data
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApiService _apiService;

        /// <summary>
        /// Konstruktor som instansierar UnitOfWork via dependency injection, [detta stämmer inte!!!]
        /// </summary>
        public MemberController()
        {
            _unitOfWork = new UnitOfWork();
            _apiService = new ApiService();
        }

        /// <summary>
        /// Hämtar alla members från databasen
        /// </summary>
        /// <returns>En samling av Member entiteter</returns>
        public IEnumerable<Member> GetAllMembers()
        {
            return _unitOfWork.Members.GetAll();
        }

        /// <summary>
        /// Skapar en ny member och lägger till i databasen
        /// </summary>
        /// <param name="member">Den specifika member entitet som skall läggas till</param>
        public void AddMember(Member member)
        {
            _unitOfWork.Members.Add(member);
            _unitOfWork.Save();
        }

        public void UpdateMember(Member updateMember)
        {
            // Mark the entity as modified
            _unitOfWork.Members.Update(updateMember);
            _unitOfWork.Save();
        }
        public void RemoveMember(Member member)
        {
            _unitOfWork.Members.Remove(member);
            _unitOfWork.Save();
        }
        public IEnumerable<Member> GetActiveMembers()
        {
            // testa om det fungerar
            return _unitOfWork.Members.GetActiveMembers();
        }

        //Metod för att logga in en användare, kan senare flyttas till en egen controller
        public Member Login(string username, string password)
        {
            return _unitOfWork.Members.Find(m => m.UserName == username && m.Password == password).FirstOrDefault();
        }
    }
}
