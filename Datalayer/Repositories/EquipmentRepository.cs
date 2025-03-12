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

        public Equipment GetEquipmentByNameAndCategory(string name, string category, string condition)
        {
            return SportsystemContext.Equipments.FirstOrDefault(e => e.EquipmentName == name
                                  && e.Category == category
                                  && e.EquipmentCondition == condition);
        }

        public IEnumerable<Equipment> GetUnavailableEquipment()
        {
            return SportsystemContext.Equipments
                .Where(e => e.EquipmentCondition == "Saknad")
                .ToList();
        }
        public IEnumerable<Equipment> GetBrokenEquipment()
        {
            return SportsystemContext.Equipments
                .Where(e => e.EquipmentCondition == "Trasig")
                .ToList();
        }
        public IEnumerable<Equipment> GetNewEquipment()
        {
            return SportsystemContext.Equipments
                .Where(e => e.EquipmentCondition == "Ny")
                .ToList();
        }
        public IEnumerable<Equipment> GetUsedEquipment()
        {
            return SportsystemContext.Equipments
                .Where(e => e.EquipmentCondition == "Använd")
                .ToList();
        }
    }
}
