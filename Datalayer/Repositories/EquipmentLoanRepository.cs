using Datalayer.Repositories.Interfaces;
using Entities;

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
    }
}
