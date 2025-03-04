using Datalayer.Repositories.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer.Repositories
{
    public class EquipmentLoanRepository : Repository<EquipmentLoan>, IEquipmentLoanRepository
    {
        public EquipmentLoanRepository(SportsystemContext context)
            : base(context)
        {
        }
        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }

        public IEnumerable<EquipmentLoan> GetAllEquipmentLoansWithMember()
        {
            return SportsystemContext.EquipmentLoans
                .Include(el => el.Member) // Inkluderar Member
                .ToList();
        }
    }
}
