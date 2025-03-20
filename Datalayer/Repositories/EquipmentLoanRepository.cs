using Datalayer.Repositories.Interfaces;
using Entities.Model;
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

        public IEnumerable<EquipmentLoan> GetAllEquipmentLoansWithMember(Member member)
        {
            return SportsystemContext.EquipmentLoans
                .Where(el => el.MemberId == member.MemberId)
                .Include(el => el.Member) // Inkluderar Member
                .Include(el => el.Equipment) // Inkluderar Equipment
                .ToList();
        }
    }
}
