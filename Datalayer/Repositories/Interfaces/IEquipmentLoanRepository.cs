using Entities;

namespace Datalayer.Repositories.Interfaces
{
    public interface IEquipmentLoanRepository : IRepository<EquipmentLoan>
    {
        IEnumerable<EquipmentLoan> GetAllEquipmentLoansWithMember();
    }
}