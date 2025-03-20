using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface IEquipmentLoanRepository : IRepository<EquipmentLoan>
    {
        IEnumerable<EquipmentLoan> GetAllEquipmentLoansWithMember(Member member);
    }
}