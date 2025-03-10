using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;

namespace Datalayer.Repositories
{
    public class EquipmentRepository : Repository<Equipment>, IEquipmentRepository
    {
        public EquipmentRepository(SportsystemContext context)
            : base(context)
        {
        }

        public SportsystemContext SportsystemContext
        {
            get { return Context as SportsystemContext; }
        }
        public void Update(Equipment equipment)
        {
            SportsystemContext.Equipments.Update(equipment);
        }
    }
}
